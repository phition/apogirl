using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;
using UnityEngine;
using UnityEngine.Rendering;

namespace ApoGirl.Presentation.Art
{
    /// <summary>
    /// 인원에 맞춰 사람을 얹는 그림 (구조의 날 옥상·헬기 안·함께·새해·전날 밤·마지막 습격).
    /// 바탕 Story/{Image}.jpg 위에 겹 Story/{Image}/{Name}.png를 자리표대로 얹어 한 장으로 합친다 — 화면은 보통 그림처럼 쓴다.
    /// 자리표는 Resources/Art/crew_scenes.json: 그때 있는 사람(People 차례)만 앞자리(Slots 차례)부터 채우고, Fixed(주인공·앞 소품)는 늘 제자리.
    /// </summary>
    public static class CrewArt
    {
        [Serializable]
        public sealed class Slot
        {
            /// <summary>몸 가운데의 가로 자리 (Shift 장면은 원래 자리에서 옮길 거리).</summary>
            public float X;

            public float Dy;
            public float Scale = 1f;

            /// <summary>앞뒤 차례 (클수록 앞).</summary>
            public int Z;
        }

        [Serializable]
        public sealed class Layer
        {
            /// <summary>사람 ID (Fixed에서는 비어 있다).</summary>
            public string Who = "";

            /// <summary>겹 그림 이름.</summary>
            public string Name = "";

            public float X;
            public float Y;
            public float W;
            public float H;

            /// <summary>몸 가운데·발치 (바탕 그림 좌표).</summary>
            public float AnchorX;

            public float AnchorY;
            public int Z;
        }

        [Serializable]
        public sealed class Scene
        {
            public string Image = "";
            public string Cast = "";
            public string[] TeacherAbsentFlags = Array.Empty<string>();
            public bool Shift;

            /// <summary>0이 아니면 밑동을 이 높이에 맞춘다 (화면 아래에서 잘리는 그림).</summary>
            public float Bottom;

            public Slot[] Slots = Array.Empty<Slot>();
            public Layer[] People = Array.Empty<Layer>();
            public Layer[] Fixed = Array.Empty<Layer>();
        }

        [Serializable]
        public sealed class Table
        {
            public int Width = 1920;
            public int Height = 1080;
            public Scene[] Scenes = Array.Empty<Scene>();
        }

        /// <summary>얹을 겹 하나: 그림 경로와 바탕 좌표의 자리.</summary>
        public readonly struct Placed
        {
            public readonly string Path;
            public readonly Rect Rect;

            public Placed(string path, Rect rect)
            {
                Path = path;
                Rect = rect;
            }
        }

        private static readonly int LayerId = Shader.PropertyToID("_Layer");
        private static readonly int RectId = Shader.PropertyToID("_Rect");
        private static readonly Dictionary<string, (string Cast, Texture2D Texture)> Made = new Dictionary<string, (string, Texture2D)>();
        private static Table _table;
        private static Material _material;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache()
        {
            _table = null;
            _material = null;
            Made.Clear();
        }

        public static Table Data
        {
            get
            {
                if (_table == null)
                {
                    var asset = Resources.Load<TextAsset>("Art/crew_scenes");
                    _table = asset != null ? JsonUtility.FromJson<Table>(asset.text) ?? new Table() : new Table();
                }

                return _table;
            }
        }

        /// <summary>지금 상태의 인원으로 합친 그림. 인원 그림이 아니거나 합칠 수 없으면 null (부르는 쪽이 바탕 그림을 쓴다).</summary>
        public static Texture2D For(string image, GameState state)
        {
            var scene = state == null || string.IsNullOrEmpty(image) ? null : Array.Find(Data.Scenes, s => s.Image == image);
            var ground = scene == null ? null : StoryArt.Story(image);
            if (ground == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                return null;
            }

            var cast = CastOf(scene, state);
            var key = string.Join(",", cast);
            if (Made.TryGetValue(image, out var made))
            {
                if (made.Cast == key && made.Texture != null)
                {
                    return made.Texture;
                }

                // 장면마다 한 장만 들고 있는다 (인원이 바뀌면 옛 그림을 버린다)
                UnityEngine.Object.Destroy(made.Texture);
                Made.Remove(image);
            }

            var texture = Compose(ground, Place(scene, cast));
            if (texture != null)
            {
                texture.name = image + " " + key;
                Made[image] = (key, texture);
            }

            return texture;
        }

        /// <summary>그 장면에 서는 사람들 (자리 수까지).</summary>
        public static List<string> CastOf(Scene scene, GameState state)
        {
            Enum.TryParse(scene.Cast, out SceneCast cast);
            var here = SceneCastRules.Of(state, cast, scene.TeacherAbsentFlags);
            return scene.People.Where(p => here.Contains(p.Who)).Take(scene.Slots.Length).Select(p => p.Who).ToList();
        }

        /// <summary>뒤에서 앞 차례의 겹과 자리.</summary>
        public static List<Placed> Place(Scene scene, List<string> cast)
        {
            var layers = new List<(int Z, Placed Layer)>();
            for (var i = 0; i < cast.Count; i++)
            {
                var person = Array.Find(scene.People, p => p.Who == cast[i]);
                var slot = scene.Slots[i];
                var centerX = scene.Shift ? person.AnchorX + slot.X : slot.X;
                var foot = (scene.Bottom > 0f ? scene.Bottom : person.AnchorY) + slot.Dy;
                var rect = new Rect(centerX - (person.AnchorX - person.X) * slot.Scale, foot - (person.AnchorY - person.Y) * slot.Scale,
                    person.W * slot.Scale, person.H * slot.Scale);
                layers.Add((slot.Z, new Placed(PathOf(scene, person), rect)));
            }

            layers.AddRange(scene.Fixed.Select(f => (f.Z, new Placed(PathOf(scene, f), new Rect(f.X, f.Y, f.W, f.H)))));
            return layers.OrderBy(l => l.Z).Select(l => l.Layer).ToList();
        }

        public static string PathOf(Scene scene, Layer layer) => scene.Image + "/" + layer.Name;

        /// <summary>바탕 위에 겹을 차례로 얹는다. 겹의 그림자·가장자리는 그림 도구와 같은 밝기(감마)로 섞는다 — 셰이더 crew_composite.</summary>
        private static Texture2D Compose(Texture2D ground, List<Placed> layers)
        {
            if (_material == null)
            {
                var shader = Resources.Load<Shader>("Art/crew_composite");
                if (shader == null || !shader.isSupported)
                {
                    return null;
                }

                _material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            }

            float width = Data.Width;
            float height = Data.Height;
            var from = RenderTexture.GetTemporary(Data.Width, Data.Height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var to = RenderTexture.GetTemporary(Data.Width, Data.Height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var active = RenderTexture.active;
            Graphics.Blit(ground, from);
            foreach (var layer in layers)
            {
                var art = StoryArt.Story(layer.Path);
                if (art == null)
                {
                    continue;
                }

                var r = layer.Rect;
                _material.SetTexture(LayerId, art);
                _material.SetVector(RectId, new Vector4(r.x / width, 1f - r.yMax / height, r.width / width, r.height / height));
                Graphics.Blit(from, to, _material);
                (from, to) = (to, from);
            }

            var result = new Texture2D(Data.Width, Data.Height, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            RenderTexture.active = from;
            result.ReadPixels(new Rect(0f, 0f, Data.Width, Data.Height), 0, 0, false);
            result.Apply(false, true);
            RenderTexture.active = active;
            RenderTexture.ReleaseTemporary(from);
            RenderTexture.ReleaseTemporary(to);
            return result;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // Point-up hexagons. All coordinates are relative to the shared 190 x 216 face.
    public sealed class HiveGridGraphic : MaskableGraphic
    {
        [SerializeField] private Texture2D cellTexture;
        [SerializeField, Range(0, 25)] private int letterIndex;
        [SerializeField] private BeeColor ink = BeeColor.Navy;
        [SerializeField] private BeeColor fill = BeeColor.SkyBlue;
        [SerializeField] private bool covered;
        [SerializeField] private HiveSectorGraphic[] sectors;
        public override Texture mainTexture => cellTexture ? cellTexture : Texture2D.whiteTexture;

        public override void SetVerticesDirty()
        {
            base.SetVerticesDirty();
            if (sectors == null) return;
            foreach (var sector in sectors)
                if (sector) sector.SetVerticesDirty();
        }

        // Native staggered rows, alternating 8 and 9 cells. Spaces separate rows.
        private static readonly string[] Glyphs =
        {
            "..####.. ..#####.. .##..##. .###.###. ##....## ###...### ######## .#######. ##....## ###...### ##....##", // A
            "######.. ########. ##....## ###...### #######. #######.. #######. ###...### ##....## ########. ######..", // B
            ".#####.. .#######. ###..... ###...... ##...... ###...... ##...... ###...... ###..... .#######. .#####..", // C
            "######.. ########. ###..##. ###...### ##....## ###...### ##....## ###...### ###..##. ########. ######..", // D
            "######## .#######. ##...... ###...... ######.. #######.. ##...... ###...... ##...... .#######. ########", // E
            "######## .#######. ##...... ###...... ######.. #######.. ##...... ###...... ##...... ###...... ##......", // F
            ".######. .#######. ###..... ###...... ##...... ###.##### ##..#### ###...### ###...## .#######. .#####..", // G
            "##....## ###...### ##....## ###...### ######## .#######. ######## ###...### ##....## ###...### ##....##", // H
            ".######. .#######. ...##... ...###... ...##... ...###... ...##... ...###... ...##... .#######. .######.", // I
            "..###### ..####### .....##. .....###. .....##. .....###. .....##. ##...###. ##...##. .######.. .####...", // J
            "##....## ###..###. ##..###. ######... #####... #####.... #####... ###.###.. ##...##. ###...### ##....##", // K
            "##...... ###...... ##...... ###...... ##...... ###...... ##...... ###...... ##...... .#######. ########", // L
            "##....## ###...### ###..### ####.#### ##.##.## ###.#.### ##....## ###...### ##....## ###...### ##....##", // M
            "##....## ####..### ####..## #####.### ##.##.## ###.#.### ##.##.## ###.##### ##..#### ###..#### ##....##", // N
            "..####.. .#######. ###..### ###...### ##....## ###...### ##....## ###...### ###..### .#######. ..####..", // O
            "######.. ########. ##....## ###...### ##....## ########. ######.. ###...... ##...... ###...... ##......", // P
            "..####.. .#######. ###..### ###...### ##....## ###...### ##.##.## ###.####. ###.###. .#######. ..##..##", // Q
            "######.. ########. ##....## ###...### ##....## ########. ######.. ###.###.. ##..###. ###..###. ##....##", // R
            ".######. .#######. ##...... ###...... ######.. .#######. ..###### ......### ......## .#######. .######.", // S
            "######## .#######. ...##... ...###... ...##... ...###... ...##... ...###... ...##... ...###... ...##...", // T
            "##....## ###...### ##....## ###...### ##....## ###...### ##....## ###...### ###..### .#######. ..####..", // U
            "##....## ###...### ##....## .##...##. .##..##. .###.###. .##..##. ..##.##.. ..####.. ...###... ...##...", // V
            "##....## ###...### ##....## ###...### ##.##.## ###.#.### ##.##.## .#######. .######. .###.###. .##..##.", // W
            "##....## ###...### .##..##. ..##.##.. ..####.. ...###... ..####.. ..##.##.. .##..##. ###...### ##....##", // X
            "##....## ###...### .##..##. ..##.##.. ..####.. ...###... ...##... ...###... ...##... ...###... ...##...", // Y
            "######## .#######. .....### ....###.. ...###.. ...###... ..###... ..###.... ###..... .#######. ########", // Z
        };

        private const float Radius = 7.65f;
        private const float Width = Radius * 1.7320508f;
        private static readonly Vector2Int[] Cells = BuildLayout();
        private readonly Dictionary<int, BeeColor> overrides = new();
        public int CellCount => Cells.Length;
        public char Letter => (char)('A' + letterIndex);

        // x is measured in half-column steps. A whole cell fits when its centre
        // is inside the large hexagon inset by one cell radius on all six sides.
        private static Vector2Int[] BuildLayout()
        {
            var result = new List<Vector2Int>();
            for (int row = -8; row <= 8; row++)
            {
                int limit = Mathf.Min(12, 24 - 3 * Mathf.Abs(row));
                for (int x = -limit; x <= limit; x++)
                    if (((x + row) & 1) == 0)
                        result.Add(new Vector2Int(x, row));
            }
            return result.ToArray();
        }

        private static readonly float[] Light = BuildLightTable();
        private BeeColor[] backgrounds;
        private bool explicitPalette;

        private static float[] BuildLightTable()
        {
            float Linear(byte c) => c <= 10 ? c / 3294.6f : Mathf.Pow((c / 255f + .055f) / 1.055f, 2.4f);
            var values = new float[BeeColorRgb.Count];
            for (int i = 0; i < values.Length; i++)
            {
                var c = BeeColorRgb.Get((BeeColor)i);
                values[i] = .05f + .2126f * Linear(c.r) + .7152f * Linear(c.g) + .0722f * Linear(c.b);
            }
            return values;
        }

        private BeeColor randomInk;
        private int paletteLetter = -1;

        // Cache the distribution across canvas rebuilds, cover changes and pooling.
        private void BuildPalette(int seed)
        {
            var rng = new System.Random(seed);
            var pool = new BeeColor[Light.Length];
            int count = 0;
            paletteLetter = letterIndex;
            for (int attempt = 0; attempt < Light.Length && count == 0; attempt++)
            {
                int id = attempt == 0 ? rng.Next(Light.Length) : ((int)randomInk + 1) % Light.Length;
                randomInk = (BeeColor)id;
                float luminance = Light[id];
                float low = Mathf.Min(Light), high = Mathf.Max(Light);
                bool lighter = high / luminance > luminance / low;
                float maxContrast = lighter ? high / luminance : luminance / low;
                for (int j = 0; j < Light.Length; j++)
                {
                    float ratio = lighter ? Light[j] / luminance : luminance / Light[j];
                    if (ratio >= Mathf.Max(3f, maxContrast * .72f)) pool[count++] = (BeeColor)j;
                }
            }
            if (count == 0) throw new InvalidOperationException("No contrasting BeeColor pair.");
            int size = rng.Next(1, Mathf.Min(6, count) + 1);
            for (int i = 0; i < size; i++)
            {
                int j = rng.Next(i, count);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            // Rotate contiguous runs of equal colors around the six fixed sectors.
            backgrounds = new BeeColor[6];
            int start = rng.Next(6);
            for (int k = 0; k < 6; k++)
                backgrounds[(start + k) % 6] = pool[k * size / 6];
        }

        // The prefab defines all six sectors. The shared center defaults to sector zero.
        private byte[] sectorByCell;
        internal int SectorOf(int index)
        {
            if (sectorByCell == null)
            {
                sectorByCell = new byte[Cells.Length];
                for (byte k = 0; k < sectors.Length; k++)
                    foreach (byte cell in sectors[k].Cells) sectorByCell[cell] = k;
            }
            return sectorByCell[index];
        }

        private bool IsStroke(int index) => IsStroke(index, letterIndex);

        internal static bool IsStroke(int index, int letterIndex)
        {
            var p = Cells[index];
            int row = p.y + 5;
            // Leave a continuous background path around all four outer corners.
            if (row < 0 || row > 10 || Mathf.Abs(p.x) > 8 || (Mathf.Abs(p.y) == 5 && Mathf.Abs(p.x) == 7)) return false;
            int offset = row / 2 * 19 + row % 2 * 9;
            return Glyphs[letterIndex][offset + (p.x + 8) / 2] == '#';
        }

        public void SetLetter(char letter) => SetLetter(letter, Guid.NewGuid().GetHashCode());

        public void SetLetter(char letter, int seed)
        {
            SetLetter(letter, ink, fill);
            explicitPalette = false;
            BuildPalette(seed);
        }

        public void SetLetter(char letter, BeeColor letterColor, BeeColor background)
        {
            int index = char.ToUpperInvariant(letter) - 'A';
            if (index < 0 || index >= 26) throw new ArgumentOutOfRangeException(nameof(letter));
            letterIndex = index;
            explicitPalette = true;
            ink = letterColor;
            fill = background;
            overrides.Clear();
            SetVerticesDirty();
        }

        // 一次绑定整盘小格，仅触发一次网格刷新。
        private Cell[] boundCells;
        internal void BindCells(Hive hive, BeeWordGameData data, BeeColor inkColor, BeeColor baseColor)
        {
            SetLetter(hive.letter, inkColor, baseColor);
            boundCells = new Cell[hive.cellIds.Length];
            for (int i = 0; i < hive.cellIds.Length; i++)
            {
                boundCells[i] = data.GetCell(hive.cellIds[i]);
                overrides[i] = boundCells[i].color;
            }
        }

        private float reveal;
        private CanvasGroup faceOpacity;
        private const float CoveredOpacity = 0.6f;

        internal void SetReveal(float progress)
        {
            if (!faceOpacity && progress < 1f && transform.parent &&
                !transform.parent.TryGetComponent(out faceOpacity))
                faceOpacity = transform.parent.gameObject.AddComponent<CanvasGroup>();
            if (faceOpacity) faceOpacity.alpha = Mathf.Lerp(CoveredOpacity, 1f, progress);
            if (covered == (progress < 1f) && reveal == progress) return;
            covered = progress < 1f;
            reveal = progress;
            SetVerticesDirty();
        }

        public void SetCellColor(int index, BeeColor value)
        {
            if ((uint)index >= Cells.Length) throw new ArgumentOutOfRangeException(nameof(index));
            overrides[index] = value;
            SetVerticesDirty();
        }

        public BeeColor GetCellColor(int index)
        {
            if (overrides.TryGetValue(index, out var value)) return value;
            if (explicitPalette) return IsStroke(index) ? ink : fill;
            if (backgrounds == null || paletteLetter != letterIndex)
                BuildPalette(Application.isPlaying ? Guid.NewGuid().GetHashCode() : GetInstanceID());
            return IsStroke(index) ? randomInk : backgrounds[SectorOf(index)];
        }

        public Vector2 GetCellCenter(int index)
        {
            var cell = Cells[index];
            return rectTransform.rect.center + new Vector2(cell.x * Width / 2, -cell.y * 1.5f * Radius) * Scale;
        }

        private float Scale => Mathf.Min(rectTransform.rect.width / 190f, rectTransform.rect.height / 216f);

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            DrawCell(mesh, Cells.Length / 2);
        }

        internal void DrawCell(VertexHelper mesh, int i)
        {
            if (boundCells != null && boundCells[i].state == CellState.Collected) return;
            float dx = Width * Scale / 2, dy = Radius * Scale;
            var p = GetCellCenter(i);
            var rgb = BeeColorRgb.Get(GetCellColor(i));
            Color tint = new Color32(rgb.r, rgb.g, rgb.b, 255);
            if (covered)
            {
                // Keep the glyph readable even when different hues have similar luminance.
                float gray = (IsStroke(i) ? .55f : .92f) * (1f - BeeWordConst.CoveredDimAlpha);
                tint = Color.Lerp(new Color(gray, gray, gray, 1f), tint, reveal);
            }
            Color32 shade = tint * color;
            int start = mesh.currentVertCount;
            mesh.AddVert(new Vector3(p.x-dx,p.y-dy), shade, Vector2.zero);
            mesh.AddVert(new Vector3(p.x-dx,p.y+dy), shade, Vector2.up);
            mesh.AddVert(new Vector3(p.x+dx,p.y+dy), shade, Vector2.one);
            mesh.AddVert(new Vector3(p.x+dx,p.y-dy), shade, Vector2.right);
            mesh.AddTriangle(start,start+1,start+2);
            mesh.AddTriangle(start,start+2,start+3);
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BGame.Battle.Client
{
    /// <summary>
    /// 逻辑棋盘的纯 Debug 表现镜像，不参与战斗判断
    /// </summary>
    public sealed class BattleGridView : IDisposable
    {
        private const float GridLocalZ = 2f;//棋盘相对战斗根节点的本地Z偏移
        private const float CellInsetRatio = 0.035f;//单格背景相对格子边长的内缩比例
        private const float GridLineWidthRatio = 0.06f;//普通网格线相对格子边长宽比例
        private const float RegionLineWidthRatio = 0.12f;//区域分隔线相对格子边长的宽度比例
        private const float BorderLineWidthRatio = 0.1f;//棋盘边框相对格子边长的宽度比例
        private const int GridSortingOrder = -4;//棋盘渲染排序值
        private const int RegionCount = 4;//棋盘区域数量
        private const int RegionSeparatorCount = RegionCount - 1;//区域分隔线数量
        private const int InnerGridLineCount = BattleGridUtils.ColumnCount - 1 + BattleGridUtils.RowCount - 1 - RegionSeparatorCount;//不包含区域分隔线的内部网格线数量
        private const int BoardFrameQuadCount = 2 + RegionCount * 2;//棋盘外框使用的矩形数量
        private const int GridQuadCapacity = BattleGridUtils.CellCount + InnerGridLineCount + RegionSeparatorCount + BoardFrameQuadCount;//棋盘Mesh需要分配的矩形总数
        
        private GameObject root;//棋盘显示根节点
        private Mesh mesh;//棋盘显示使用的运行时 Mesh
        private Material material;//棋盘显示使用的运行时材质

        /// <summary>
        /// 在战斗根节点下创建棋盘显示对象
        /// </summary>
        public bool Create(Transform battleRoot)
        {
            if (battleRoot == null)
                return false;

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                Debug.LogError("BattleGridView 创建失败：找不到 Sprites/Default Shader");
                return false;
            }

            root = new GameObject("battle_grid_view");
            root.transform.SetParent(battleRoot, false);
            root.transform.localPosition = new Vector3(0f, 0f, GridLocalZ);
            root.layer = battleRoot.gameObject.layer;

            MeshFilter meshFilter = root.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = root.AddComponent<MeshRenderer>();
            mesh = BuildMesh();
            meshFilter.sharedMesh = mesh;

            material = new Material(shader)
            {
                name = "battle_grid_view_material",
                hideFlags = HideFlags.HideAndDontSave,
            };
            meshRenderer.sharedMaterial = material;
            meshRenderer.sortingOrder = GridSortingOrder;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            meshRenderer.lightProbeUsage = LightProbeUsage.Off;
            meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            meshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            meshRenderer.allowOcclusionWhenDynamic = false;
            return true;
        }

        /// <summary>
        /// 设置棋盘显示对象是否可见
        /// </summary>
        public void SetVisible(bool visible)
        {
            if (root != null && root.activeSelf != visible)
                root.SetActive(visible);
        }

        /// <summary>
        /// 释放棋盘显示对象及其运行时资源
        /// </summary>
        public void Dispose()
        {
            if (root != null)
                UnityEngine.Object.Destroy(root);
            if (mesh != null)
                UnityEngine.Object.Destroy(mesh);
            if (material != null)
                UnityEngine.Object.Destroy(material);
            root = null;
            mesh = null;
            material = null;
        }

        /// <summary>
        /// 构建包含格子背景和网格线的棋盘 Mesh
        /// </summary>
        private Mesh BuildMesh()
        {
            GridMeshBuilder builder = new GridMeshBuilder(GridQuadCapacity);
            AddCellBackgrounds(builder);
            AddGridLines(builder);
            AddRegionSeparators(builder);
            AddBoardFrame(builder);
            return builder.CreateMesh("battle_grid_view_mesh");
        }

        /// <summary>
        /// 添加所有格子的区域背景
        /// </summary>
        private void AddCellBackgrounds(GridMeshBuilder builder)
        {
            float minX = BattleGridUtils.MinX.AsFloat();
            float maxY = BattleGridUtils.MaxY.AsFloat();
            float cellSize = BattleGridUtils.CellSize.AsFloat();
            float cellInset = cellSize * CellInsetRatio;
            for (int row = 0; row < BattleGridUtils.RowCount; row++)
            {
                float top = maxY - row * cellSize - cellInset;
                float bottom = top - cellSize + cellInset * 2f;
                for (int column = 0; column < BattleGridUtils.ColumnCount; column++)
                {
                    float left = minX + column * cellSize + cellInset;
                    float right = left + cellSize - cellInset * 2f;
                    builder.AddQuad(left, bottom, right, top, GetCellColor(row, column));
                }
            }
        }

        /// <summary>
        /// 获取指定格子的区域背景颜色
        /// </summary>
        private Color32 GetCellColor(int row, int column)
        {
            bool alternate = (row + column) % 2 == 0;
            BattleGridRegion region = BattleGridUtils.GetRegion(new BattleGridCoord(row, column));
            switch (region)
            {
                case BattleGridRegion.Spawn:
                    return new Color32(166, 76, 58, alternate ? (byte)48 : (byte)36);
                case BattleGridRegion.Transition:
                    return new Color32(47, 150, 177, alternate ? (byte)54 : (byte)42);
                case BattleGridRegion.Hero:
                    return new Color32(188, 146, 45, alternate ? (byte)48 : (byte)36);
                default:
                    return new Color32(38, 121, 145, alternate ? (byte)44 : (byte)32);
            }
        }

        /// <summary>
        /// 添加普通行列网格线
        /// </summary>
        private void AddGridLines(GridMeshBuilder builder)
        {
            float minX = BattleGridUtils.MinX.AsFloat();
            float maxX = BattleGridUtils.MaxX.AsFloat();
            float minY = BattleGridUtils.MinY.AsFloat();
            float maxY = BattleGridUtils.MaxY.AsFloat();
            float cellSize = BattleGridUtils.CellSize.AsFloat();
            float gridLineWidth = cellSize * GridLineWidthRatio;
            Color32 gridColor = new Color32(126, 213, 231, 112);
            for (int column = 1; column < BattleGridUtils.ColumnCount; column++)
            {
                float x = minX + column * cellSize;
                builder.AddQuad(x - gridLineWidth * 0.5f, minY,
                    x + gridLineWidth * 0.5f, maxY, gridColor);
            }

            for (int rowFromBottom = 1; rowFromBottom < BattleGridUtils.RowCount; rowFromBottom++)
            {
                int rowFromTop = BattleGridUtils.RowCount - rowFromBottom;
                if (rowFromTop == BattleGridUtils.TransitionStartRow ||
                    rowFromTop == BattleGridUtils.CombatStartRow ||
                    rowFromTop == BattleGridUtils.HeroStartRow)
                    continue;

                float y = minY + rowFromBottom * cellSize;
                builder.AddQuad(minX, y - gridLineWidth * 0.5f,
                    maxX, y + gridLineWidth * 0.5f, gridColor);
            }
        }

        /// <summary>
        /// 添加各逻辑区域之间的强调分隔线
        /// </summary>
        private void AddRegionSeparators(GridMeshBuilder builder)
        {
            float lineWidth = BattleGridUtils.CellSize.AsFloat() * RegionLineWidthRatio;
            AddRegionLine(builder, BattleGridUtils.TransitionStartRow, lineWidth, new Color32(224, 111, 76, 188));
            AddRegionLine(builder, BattleGridUtils.CombatStartRow, lineWidth, new Color32(77, 201, 225, 204));
            AddRegionLine(builder, BattleGridUtils.HeroStartRow, lineWidth, new Color32(235, 191, 65, 212));
        }

        /// <summary>
        /// 添加按区域着色的棋盘外框
        /// </summary>
        private void AddBoardFrame(GridMeshBuilder builder)
        {
            float borderLineWidth = BattleGridUtils.CellSize.AsFloat() * BorderLineWidthRatio;
            float halfWidth = borderLineWidth * 0.5f;
            float minX = BattleGridUtils.MinX.AsFloat();
            float maxX = BattleGridUtils.MaxX.AsFloat();
            float minY = BattleGridUtils.MinY.AsFloat();
            float maxY = BattleGridUtils.MaxY.AsFloat();
            builder.AddQuad(minX - halfWidth, maxY - halfWidth, maxX + halfWidth, maxY + halfWidth,
                new Color32(224, 111, 76, 196));
            builder.AddQuad(minX - halfWidth, minY - halfWidth, maxX + halfWidth, minY + halfWidth,
                new Color32(235, 191, 65, 208));

            AddSideBorderSegment(builder, 0, BattleGridUtils.SpawnRowCount,
                borderLineWidth, new Color32(224, 111, 76, 190));
            AddSideBorderSegment(builder, BattleGridUtils.TransitionStartRow,
                BattleGridUtils.TransitionRowCount, borderLineWidth, new Color32(77, 201, 225, 204));
            AddSideBorderSegment(builder, BattleGridUtils.CombatStartRow,
                BattleGridUtils.CombatRowCount, borderLineWidth, new Color32(126, 213, 231, 184));
            AddSideBorderSegment(builder, BattleGridUtils.HeroStartRow,
                BattleGridUtils.HeroRowCount, borderLineWidth, new Color32(235, 191, 65, 204));
        }

        /// <summary>
        /// 添加指定区域左右两侧的边框线段
        /// </summary>
        private void AddSideBorderSegment(GridMeshBuilder builder, int startRow, int rowCount,
            float lineWidth, Color32 color)
        {
            float halfWidth = lineWidth * 0.5f;
            float top = BattleGridUtils.MaxY.AsFloat() - startRow * BattleGridUtils.CellSize.AsFloat();
            float bottom = top - rowCount * BattleGridUtils.CellSize.AsFloat();
            float minX = BattleGridUtils.MinX.AsFloat();
            float maxX = BattleGridUtils.MaxX.AsFloat();
            builder.AddQuad(minX - halfWidth, bottom, minX + halfWidth, top, color);
            builder.AddQuad(maxX - halfWidth, bottom, maxX + halfWidth, top, color);
        }

        /// <summary>
        /// 添加指定起始行的横向区域分隔线
        /// </summary>
        private void AddRegionLine(GridMeshBuilder builder, int startRow, float lineWidth, Color32 color)
        {
            float y = BattleGridUtils.MaxY.AsFloat() - startRow * BattleGridUtils.CellSize.AsFloat();
            builder.AddQuad(BattleGridUtils.MinX.AsFloat(), y - lineWidth * 0.5f,
                BattleGridUtils.MaxX.AsFloat(), y + lineWidth * 0.5f, color);
        }

        /// <summary>
        /// 收集棋盘矩形数据并生成单个 Mesh
        /// </summary>
        private sealed class GridMeshBuilder
        {
            private readonly List<Vector3> vertices; //Mesh 顶点列表
            private readonly List<Color32> colors; //Mesh 顶点颜色列表
            private readonly List<int> triangles; //Mesh 三角形索引列表

            /// <summary>
            /// 按预计矩形数量预分配 Mesh 数据容器
            /// </summary>
            public GridMeshBuilder(int quadCapacity)
            {
                vertices = new List<Vector3>(quadCapacity * 4);
                colors = new List<Color32>(quadCapacity * 4);
                triangles = new List<int>(quadCapacity * 6);
            }

            /// <summary>
            /// 添加一个轴对齐矩形的顶点颜色和三角形索引
            /// </summary>
            public void AddQuad(float minX, float minY, float maxX, float maxY, Color32 color)
            {
                int firstVertex = vertices.Count;
                vertices.Add(new Vector3(minX, minY, 0f));
                vertices.Add(new Vector3(maxX, minY, 0f));
                vertices.Add(new Vector3(maxX, maxY, 0f));
                vertices.Add(new Vector3(minX, maxY, 0f));
                colors.Add(color);
                colors.Add(color);
                colors.Add(color);
                colors.Add(color);
                triangles.Add(firstVertex);
                triangles.Add(firstVertex + 1);
                triangles.Add(firstVertex + 2);
                triangles.Add(firstVertex);
                triangles.Add(firstVertex + 2);
                triangles.Add(firstVertex + 3);
            }

            /// <summary>
            /// 使用已收集的数据创建运行时 Mesh
            /// </summary>
            public Mesh CreateMesh(string meshName)
            {
                Mesh result = new Mesh
                {
                    name = meshName,
                    hideFlags = HideFlags.HideAndDontSave,
                };
                result.SetVertices(vertices);
                result.SetColors(colors);
                result.SetTriangles(triangles, 0);
                result.RecalculateBounds();
                return result;
            }
        }
    }
}

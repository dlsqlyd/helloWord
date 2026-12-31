using System.Collections.Generic;
using UnityEngine;

namespace Slot.Game
{
    // Convex polygons stay in the original fruit's local frame, including previous cuts.
    internal sealed class FruitSolid
    {
        sealed class Face
        {
            internal Vector3[] points;
            internal bool flesh;
        }

        readonly List<Face> faces = new();
        // 在当前切割后的凸体上沿单位法线求支撑区间。负值表示刀面穿过果肉。
        internal float Clearance(Vector3 normal,float offset)
        {
            float min=float.PositiveInfinity, max=float.NegativeInfinity;
            foreach(var face in faces)
                foreach(var point in face.points)
                {
                    float projection=Vector3.Dot(normal,point);
                    min=Mathf.Min(min,projection);
                    max=Mathf.Max(max,projection);
                }
            return Mathf.Max(min-offset,offset-max);
        }

        internal float Volume { get; private set; }
        internal Vector3 Center { get; private set; }

        void Add(List<Vector3> points, bool flesh)
        {
            if (points.Count>=3) faces.Add(new Face { points=points.ToArray(), flesh=flesh });
        }

        internal static FruitSolid Create(Vector3 radii)
        {
            var solid=new FruitSolid();
            Vector3 Point(int i,int j)
            {
                float a=i*Mathf.PI/8, b=(j-4)*Mathf.PI/8;
                if (j==0 || j==8) return Vector3.up*(j==0?-radii.y:radii.y);
                return Vector3.Scale(radii,new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b)));
            }
            for (int i=0;i<16;i++)
            for (int j=0;j<8;j++)
            {
                var poly=new List<Vector3>{Point(i,j),Point(i,j+1)};
                if (j<7) poly.Add(Point((i+1)%16,j+1));
                if (j>0) poly.Add(Point((i+1)%16,j));
                solid.Add(poly,false);
            }
            solid.Measure();
            return solid;
        }

        void Measure()
        {
            Vector3 inside=Vector3.zero;
            foreach (var f in faces) inside+=f.points[0];
            inside/=faces.Count;
            float weight=0;
            Vector3 sum=Vector3.zero;
            foreach (var f in faces)
            {
                var p=f.points;
                Vector3 n=Vector3.Cross(p[1]-p[0],p[2]-p[0]);
                if (Vector3.Dot(n,p[0]-inside)<0) System.Array.Reverse(p);
                for (int i=2;i<p.Length;i++)
                {
                    float v=Mathf.Abs(Vector3.Dot(p[0]-inside,Vector3.Cross(p[i-1]-inside,p[i]-inside)));
                    weight+=v;
                    sum+=(inside+p[0]+p[i-1]+p[i])*v;
                }
            }
            Volume=weight/6;
            Center=weight>0 ? sum/(4*weight) : inside;
        }

        static void Unique(List<Vector3> points,Vector3 p)
        {
            foreach (var other in points) if ((other-p).sqrMagnitude<1e-10f) return;
            points.Add(p);
        }

        internal Vector3 CutCenter { get; private set; }

        internal bool Slice(Vector3 normal,float offset,out FruitSolid keep,out FruitSolid chip)
        {
            keep=new FruitSolid();
            chip=new FruitSolid();
            var rim=new List<Vector3>();
            foreach (var face in faces)
            {
                var left=new List<Vector3>();
                var right=new List<Vector3>();
                var p=face.points;
                Vector3 a=p[p.Length-1];
                float da=Vector3.Dot(normal,a)-offset;
                foreach (Vector3 b in p)
                {
                    float db=Vector3.Dot(normal,b)-offset;
                    if ((da<0)!=(db<0))
                    {
                        Vector3 hit=a+(b-a)*(da/(da-db));
                        Unique(left,hit); Unique(right,hit); Unique(rim,hit);
                    }
                    Unique(db<0?left:right,b);
                    a=b; da=db;
                }
                keep.Add(left,face.flesh);
                chip.Add(right,face.flesh);
            }
            if (rim.Count<3) return false;
            Vector3 pivot=Vector3.zero;
            foreach (var p in rim) pivot+=p;
            pivot/=rim.Count;
            keep.CutCenter=chip.CutCenter=pivot;
            Vector3 x=(rim[0]-pivot).normalized, y=Vector3.Cross(normal,x);
            float Angle(Vector3 p)=>Mathf.Atan2(Vector3.Dot(p-pivot,y),Vector3.Dot(p-pivot,x));
            rim.Sort((a,b)=>Angle(a).CompareTo(Angle(b)));
            keep.Add(rim,true); chip.Add(rim,true);
            keep.Measure(); chip.Measure();
            if (keep.Volume<chip.Volume) (keep,chip)=(chip,keep);
            return chip.Volume>Volume*.001f && Mathf.Abs(keep.Volume+chip.Volume-Volume)<Volume*.002f;
        }

        internal Mesh Build()
        {
            var vertices=new List<Vector3>();
            var triangles=new List<int>();
            var uv=new List<Vector2>();
            foreach (var face in faces)
            {
                int start=vertices.Count;
                foreach (var point in face.points)
                {
                    vertices.Add(point-Center);
                    uv.Add(new Vector2(face.flesh?1:0,0));
                }
                for (int i=2;i<face.points.Length;i++)
                {
                    triangles.Add(start); triangles.Add(start+i-1); triangles.Add(start+i);
                }
            }
            var mesh=new Mesh { name="Fruit • convex cut" };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}

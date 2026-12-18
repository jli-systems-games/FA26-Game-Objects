using System.Collections.Generic;
using UnityEngine;

// Batch the fixed scenery by ink plate. Every vertex belongs to real 3D geometry.
internal sealed class WorksGeometry {
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly List<int>[] indices={new List<int>(),new List<int>(),new List<int>(),new List<int>()};
    void Quad(int slot,Vector3 a,Vector3 b,Vector3 c,Vector3 d){
        int k=vertices.Count;
        vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
        indices[slot].AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
    }
    public void Tube(Vector3 a,Vector3 b,float r,int slot=0,int count=10,float end=-1){
        Vector3 axis=(b-a).normalized;
        Vector3 x=Vector3.Cross(axis,Mathf.Abs(axis.y)>.92f?Vector3.forward:Vector3.up).normalized;
        Vector3 y=Vector3.Cross(axis,x);
        if(end<0)end=r;
        Vector3 prev=x;
        for(int j=1;j<=count;j++){
            float angle=j*6.283185f/count;
            Vector3 v=x*Mathf.Cos(angle)+y*Mathf.Sin(angle);
            Quad(slot,a+prev*r,a+v*r,b+v*end,b+prev*end);
            prev=v;
        }
    }
    void Cable(Vector3 a,Vector3 b,float sag,float r,int slot){
        Vector3 last=a;
        for(int k=1;k<=18;k++){
            float f=k/18f;var next=Vector3.Lerp(a,b,f)-Vector3.up*(4*f*(1-f)*sag);
            Tube(last,next,r,slot,5);last=next;
        }
    }
    void Span(Vector3 a,Vector3 b,int steps){
        Vector3 y=Vector3.up,z=Vector3.Cross(y,(b-a).normalized);
        for(int s=-1;s<=1;s+=2){
            var l=a+z*s;var r=b+z*s;
            Tube(l,r,.16f,0,6);Tube(l+y*1.8f,r+y*1.8f,.105f,0,6);
            for(int i=0;i<steps;i++){
                var p=Vector3.Lerp(l,r,i/(float)steps);var q=Vector3.Lerp(l,r,(i+1f)/steps);
                Tube(p+y*(i%2)*1.8f,q+y*(1-i%2)*1.8f,.076f,0,5);
            }
        }
        for(int s=-1;s<=1;s++)Tube(a+z*s*.52f+y*.58f,b+z*s*.52f+y*.58f,.25f,s==0?2:1);
        Cable(a,b,2,.04f,0);Cable(a,b,3,.035f,0);
    }
    public void Factory(Vector3[] sites){
        Vector3 y=Vector3.up,x=Vector3.right,z=Vector3.forward;
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<7;j++){
                var p=new Vector3(s*(32+j%2*7),0,-30+12*j);float h=26+14*Mathf.Sin(j*3.9f+s)+j*2;
                Tube(p,p+y*h,4.7f,1,36);
                Tube(p+y*h,p+y*(h+2),4.7f,0,36,.4f);
                for(int n=0;n<6;n++)Tube(p+y*(h*n/6),p+y*(h*n/6+.24f),4.86f,n==5?2:0,36);
                for(int n=-1;n<=1;n++)Tube(p-x*s*4.85f+z*n*.59f,p-x*s*4.85f+z*n*.59f+y*h,.16f,0);
                if(j%2==0){
                    Vector3 c=p+x*s*10+z*6;
                    Tube(c,c+y*69,2.7f,0,24,1.4f);
                    for(int k=0;k<4;k++)Tube(c+y*(51+5*k),c+y*(53+5*k),1.8f-.07f*k,2,24);
                }
            }
            Span(new Vector3(s*23,12,-31),new Vector3(s*23,12,36),34);
        }
        for(int j=0;j<3;j++){
            var p=sites[j]+z*2.7f;int side=j==1?-1:1;
            var top=p+y*(9+j*2);
            Span(top,top+x*(side*29-p.x),13);
            Tube(p+y*2,top,1.75f,1,28);Tube(p+y*.35f,p+y*2,.58f,0,28,1.76f);
            Tube(top,top+y*.65f,1.75f,0,28,.45f);
            for(int n=0;n<4;n++)Tube(p+y*(2+n*2),p+y*(2.13f+n*2),1.85f,n==2?2:0,32);
            for(int n=-1;n<=1;n+=2){
                var f=p+x*n*1.65f-z*.95f;
                Tube(f,f+y*8,.18f,0);Tube(f+y*8,f+y*8+x*n*2,.18f,0);
                Tube(f+y*.8f,f+y*2,.195f,2);
            }
            for(int n=0;n<31+j*6;n++)Tube(p+x*.96f+y*(n*.35f+.36f)-z*1.78f,p+x*1.56f+y*(n*.35f+.36f)-z*1.78f,.034f,0,5);
            for(int n=0;n<2;n++)Tube(p+x*(.96f+n*.6f)+y*.15f-z*1.78f,p+x*(.96f+n*.6f)+y*(11.3f+j*2)-z*1.78f,.04f,0);
            for(int k=0;k<=j;k++)Tube(p+y*4.7f+x*(k-j*.5f)*.31f-z*1.8f,p+y*5.7f+x*(k-j*.5f)*.31f-z*1.8f,.075f,3);
        }
        Span(new Vector3(-35,15,26),new Vector3(35,15,26),32);
        for(int i=0;i<8;i++)Cable(new Vector3(-24,18,-6+i*.56f),new Vector3(26,14,21+i*.65f),4+i*.54f,.040f,0);
    }
    public void Conservatory(Vector3[] points){
        // Serial arches rotate around an open nave. A band of colour threads the inner edge.
        for(int k=0;k<25;k++){
            float z=k*3.2f-38,spin=Mathf.Sin(k*.33f);
            for(int j=0;j<31;j++){
                float a=j*Mathf.PI/31,b=(j+1)*Mathf.PI/31;
                Vector3 u=new Vector3(Mathf.Cos(a)*25,Mathf.Sin(a)*22,0);
                Vector3 v=new Vector3(Mathf.Cos(b)*25,Mathf.Sin(b)*22,0);
                Vector3 p=new Vector3(0,0,z+spin*u.y*.28f),q=new Vector3(0,0,z+spin*v.y*.28f);
                var depth=Vector3.forward*.72f;
                if(Mathf.Abs(j-15-spin*8)<3)continue;
                Quad(0,p+u,q+v,q+v+depth,p+u+depth);
                Quad(0,p+u,p+u*1.13f,q+v*1.13f,q+v);
                Quad(0,p+u+depth,q+v+depth,q+v*1.13f+depth,p+u*1.13f+depth);
                if(k%4==0)Quad(1+k/4%3,p+u*.998f,q+v*.998f,q+v*.998f+depth*.16f,p+u*.998f+depth*.16f);
            }
        }
        for(int i=0;i<3;i++){
            var p=points[i];
            for(int j=0;j<22;j++){
                float a=j*6.283185f/22;
                Vector3 u=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var v=p+u*3.3f;
                Tube(v+Vector3.up*5,v+u*3+Vector3.up*(9+Mathf.Sin(3*a+i)*2),.10f,i+1,5,.023f);
            }
        }
    }
    public Mesh Finish(Transform parent,string name,Material[] mats){
        var mesh=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        mesh.SetVertices(vertices);mesh.subMeshCount=4;
        for(int i=0;i<4;i++)mesh.SetTriangles(indices[i],i);
        mesh.SetUVs(0,vertices.ConvertAll(p=>new Vector2((p.x+p.z)*.17f,p.y*.17f)));
        mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
        var g=new GameObject(name);g.transform.SetParent(parent,false);
        g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterials=mats;
        return mesh;
    }
}

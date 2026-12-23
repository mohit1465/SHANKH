using UnityEngine;
using System.Collections.Generic;
public sealed class Remains:MonoBehaviour{
 public readonly List<Mesh> meshes=new();
 void OnDestroy(){foreach(var m in meshes)if(m)Destroy(m);}
}

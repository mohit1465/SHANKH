using UnityEngine;
public sealed class CrashSensor:MonoBehaviour{
 public System.Action<Collision> impact;
 public System.Action<Collision> scrape;
 void OnCollisionStay(Collision c){if(c.contactCount>0)scrape?.Invoke(c);}
 void OnCollisionEnter(Collision collision){if(collision.contactCount>0)impact?.Invoke(collision);}
}

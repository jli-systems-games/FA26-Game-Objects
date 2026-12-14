using System;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class LiminalPlayableBootstrap : MonoBehaviour
{
    public const string ResourceRoot="LiminalPlayable/";
    public bool ready;
    public bool secondScenePreview;
    public int showcaseChapter;
    void Awake(){if(Application.isPlaying&&!transform.Find("GENERATED_PLAYABLE"))Build();}
    public GameObject Build()
    {
        var previous=transform.Find("GENERATED_PLAYABLE");if(previous)return previous.gameObject;
        var envAsset=Resources.Load<GameObject>(ResourceRoot+"Environment");
        var playerAsset=Resources.Load<GameObject>(ResourceRoot+"GeometricPlayer");
        var cement=Resources.Load<Material>(ResourceRoot+"M_Concrete");
        var cold=Resources.Load<Material>(ResourceRoot+"M_Concrete_Cold");
        var sky=Resources.Load<Material>(ResourceRoot+"M_PollutedSky");
        if(!envAsset||!playerAsset||!cement||!sky)throw new InvalidOperationException("LiminalPlayable assets still importing, or required Resources are missing.");
        var root=new GameObject("GENERATED_PLAYABLE");root.transform.SetParent(transform,false);
        var env=Instantiate(envAsset,root.transform);env.name="BLENDER_ENVIRONMENT__same_floor_two_sides";env.transform.localPosition=Vector3.zero;
        foreach(var r in env.GetComponentsInChildren<Renderer>(true))
        {
            r.sharedMaterial=r.bounds.center.y < -4&&cold?cold:cement;
            r.shadowCastingMode=ShadowCastingMode.On;r.receiveShadows=true;
            if(!r.name.StartsWith("Slab_")&&r.GetComponent<MeshFilter>())
            {var box=r.gameObject.AddComponent<BoxCollider>();var mesh=r.GetComponent<MeshFilter>().sharedMesh;box.center=mesh.bounds.center;box.size=mesh.bounds.size;}
        }
        var player=new GameObject("PLAYER__hold_SPACE_to_form");player.layer=2;player.transform.SetParent(root.transform,false);
        var body=Instantiate(playerAsset,player.transform);body.name="GEOMETRIC_BODY__Alive_blendshapes";body.transform.localPosition=Vector3.zero;body.transform.localRotation=Quaternion.identity;
        foreach(var t in body.GetComponentsInChildren<Transform>(true))t.gameObject.layer=2;
        foreach(var r in body.GetComponentsInChildren<Renderer>(true)){r.sharedMaterial=Resources.Load<Material>(ResourceRoot+"M_AuthoredLife");r.shadowCastingMode=ShadowCastingMode.On;}
        foreach(var a in body.GetComponentsInChildren<Animator>(true))a.enabled=false;
        var capsule=player.AddComponent<CharacterController>();capsule.height=1.5f;capsule.radius=.32f;capsule.center=new Vector3(0,.75f,0);capsule.stepOffset=.22f;capsule.skinWidth=.035f;capsule.minMoveDistance=0;capsule.slopeLimit=48;capsule.enabled=false;
        var cameraObj=new GameObject("Liminal_Playable_Camera");cameraObj.tag="MainCamera";cameraObj.transform.SetParent(root.transform,false);
        var camera=cameraObj.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.Skybox;camera.nearClipPlane=.035f;camera.farClipPlane=1000;camera.fieldOfView=65;camera.allowHDR=true;cameraObj.AddComponent<AudioListener>();
        var floorObj=new GameObject("MOVING_FLOOR__675_instances_49_local_colliders");floorObj.transform.SetParent(root.transform,false);
        var floor=floorObj.AddComponent<LiminalFloor>();floor.environment=env.transform;floor.follow=player.transform;floor.concrete=cement;
        var weatherObj=new GameObject("POLLUTION_WIND_LIGHTNING");weatherObj.transform.SetParent(root.transform,false);
        var weather=weatherObj.AddComponent<LiminalWeather>();weather.follow=player.transform;weather.skyTemplate=sky;weather.dustMaterial=Resources.Load<Material>(ResourceRoot+"M_Dust");weather.lightningMaterial=Resources.Load<Material>(ResourceRoot+"M_Lightning");
        weather.upperLight=Directional(root.transform,"Overcast_upper",new Vector3(42,-24,0),new Color(.79f,.84f,.77f),.90f);
        weather.lowerLight=Directional(root.transform,"Overcast_other_side",new Vector3(222,-24,0),new Color(.60f,.72f,.90f),0);
        var controller=player.AddComponent<LiminalMechanismController>();controller.body=body.transform;controller.playerCamera=camera;controller.capsule=capsule;controller.field=floor;controller.weather=weather;controller.startOnOtherSide=secondScenePreview;controller.startShowcaseChapter=showcaseChapter;
        var crack=new GameObject("MECHANISM__crossing_at_Z4");crack.transform.SetParent(root.transform,false);crack.transform.position=new Vector3(0,0,4);
        // A restrained crack, aligned to the existing grid rather than an unrelated glowing portal.
        var line=crack.AddComponent<LineRenderer>();line.sharedMaterial=Resources.Load<Material>(ResourceRoot+"M_Seam");line.positionCount=3;line.useWorldSpace=true;line.startWidth=line.endWidth=.025f;line.SetPositions(new[]{new Vector3(-1.1f,.14f,4),new Vector3(0,.14f,4),new Vector3(0,.14f,5.1f)});
        RenderSettings.skybox=sky;RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.30f,.32f,.29f);
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=new Color(.43f,.46f,.43f);RenderSettings.fogDensity=.0068f;
        floor.Initialize();
        player.transform.position=new Vector3(0,floor.SurfaceAt(new Vector3(0,0,-8),false)-.9f,-8);
        body.transform.localScale=new Vector3(1,.07f,1);
        camera.transform.position=new Vector3(2.1f,2.0f,-11.6f);camera.transform.LookAt(new Vector3(0,.6f,-8));
        ready=true;return root;
    }
    static Light Directional(Transform parent,string name,Vector3 euler,Color color,float intensity)
    {var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.rotation=Quaternion.Euler(euler);var l=g.AddComponent<Light>();l.type=LightType.Directional;l.color=color;l.intensity=intensity;l.shadows=LightShadows.Soft;l.shadowStrength=.65f;l.shadowBias=.08f;return l;}
}

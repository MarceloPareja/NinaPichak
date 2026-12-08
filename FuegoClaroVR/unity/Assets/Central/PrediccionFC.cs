using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

[Serializable] public class PronoPropsFC {public float longitude,latitude,probability; public string risk_level,province,prediction_date,model_version;}
[Serializable] public class PronoFeatureFC {public PronoPropsFC properties;}
[Serializable] public class PronoDatosFC {public PronoFeatureFC[] features;}
[Serializable] public class PronoRespFC {public PronoDatosFC data;}
public partial class GuardiaFC {
    IEnumerator ActualizarRiesgo(){
        consulta=true;int i=horizonte;int dias=capas[i].days;estado="Consultando predicción…";
        using(var req=UnityWebRequest.Get(api.TrimEnd('/')+"/susceptibility?level=cell&format=json&window_days="+dias)){
            req.timeout=15;yield return req.SendWebRequest();
            try{
                if(req.result!=UnityWebRequest.Result.Success)throw new Exception();
                var raw=JsonUtility.FromJson<PronoRespFC>(req.downloadHandler.text);
                var props=raw.data.features.Select(f=>f.properties).Where(p=>p!=null&&!string.IsNullOrEmpty(p.risk_level)&&!string.IsNullOrEmpty(p.prediction_date)).ToArray();
                if(props.Length==0)throw new Exception();
                capas[i]=new HorizonteFC{days=dias,date=props[0].prediction_date,version=props[0].model_version,cells=props.Select(p=>new CeldaFC{lon=p.longitude,lat=p.latitude,p=p.probability,province=p.province,level=p.risk_level}).ToArray()};
                estado="Pronóstico actualizado · "+capas[i].date;if(riesgo&&horizonte==i)Redibujar();
            }catch{estado="Pronóstico en línea sin respuesta válida · se conserva la capa cargada";}
        }consulta=false;
    }
}

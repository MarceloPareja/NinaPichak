using System.Text;
using UnityEngine;

public partial class GuardiaFC
{
    TextMesh tituloLogroMisionVR,logroMisionVR,tituloMejoraMisionVR,mejoraMisionVR,exposicionMisionVR;

    void DibujarInformeMision()
    {
        var m=informeMision;
        var r=informeEjercicio;
        RectColor(new Rect(0,0,Screen.width,Screen.height),new Color(.012f,.036f,.048f,.77f));
        float ancho=Mathf.Min(EscalaContenedorUI(665f),Screen.width-28);
        float alto=Mathf.Min(EscalaContenedorUI(585f),Screen.height-26);
        var rect=new Rect((Screen.width-ancho)*.5f,(Screen.height-alto)*.5f,ancho,alto);
        RectColor(rect,FondoOperacion);
        RectColor(new Rect(rect.x,rect.y,ancho,3),Cian);
        GUILayout.BeginArea(new Rect(rect.x+18,rect.y+14,ancho-36,alto-26));
        scrollInforme=GUILayout.BeginScrollView(scrollInforme);
        int talla=TallaCuerpoUI(15);
        int tallaSeccion=TallaCuerpoUI(18);
        Etiqueta((m.Region+" · "+m.Titulo).ToUpperInvariant(),talla,Cian,true);
        Etiqueta(m.Estado,TallaTituloUI(26),Color.white,true);
        string progreso=m.IncluyeRescate?$" · {r.Rescatados}/{r.Animales} animales a salvo":"";
        Etiqueta($"{m.Completados}/{m.Pasos.Length} objetivos · {r.Tiempo} de ejercicio"+progreso,talla,TextoSuave);
        GUILayout.Space(10);
        Etiqueta("Qué hiciste bien",tallaSeccion,Cian,true);
        Etiqueta(m.Logro,talla,Color.white);
        GUILayout.Space(7);
        Etiqueta("Qué puedes mejorar",tallaSeccion,AlertaOperacion,true);
        Etiqueta(m.Mejora,talla,Color.white);
        GUILayout.Space(9);
        for(int i=0;i<m.Pasos.Length;i++)
        {
            string estado=i<m.Completados?"Hecho":"Pendiente";
            Etiqueta($"{estado} · {MisionGuiadaFC.Nombre(m.Pasos[i])}",talla,i<m.Completados?Color.white:TextoSuave);
        }
        GUILayout.Space(6);
        Etiqueta($"Exposición alta {m.SegundosDeRiesgo:F0} s · Oxígeno mínimo {m.OxigenoMinimo:F0} %",talla,TextoSuave);
        Etiqueta($"Sectores activos {r.Activas} · Apagados por ti {r.Apagadas} · Descargas aéreas {habitat.DescargasAereas}",talla,TextoSuave);
        if(r.Tramos>0)Etiqueta($"Zanjas excavadas {r.Tramos} · Tramos que frenaron el frente {r.ConEfecto}",talla,TextoSuave);
        GUILayout.Space(9);
        GUILayout.BeginHorizontal();
        bool repetir=BotonOperativo("Repetir · Enter",true);
        bool salir=BotonOperativo("Volver al atlas · Esc");
        GUILayout.EndHorizontal();
        GUILayout.EndScrollView();GUILayout.EndArea();
        if(repetir)RepetirEjercicio(false);
        else if(salir)Salir();
    }

    void MostrarInformeMisionVR(ResultadoEjercicioFC r)
    {
        var m=informeMision;
        tituloInformeVR.transform.localPosition=new Vector3(0,.365f,-.030f);
        string encabezado=(m.Region+" · "+m.Titulo).ToUpperInvariant();
        tituloInformeVR.characterSize=.0128f*Mathf.Min(1,31f/encabezado.Length);
        tituloInformeVR.text=encabezado;
        datosInformeVR.transform.localPosition=new Vector3(0,.255f,-.029f);
        datosInformeVR.characterSize=.0106f;
        string resumen=m.IncluyeRescate?$"{r.Rescatados}/{r.Animales} a salvo":$"{r.Apagadas} sectores apagados";
        datosInformeVR.text=$"{m.Estado}\n{m.Completados}/{m.Pasos.Length} objetivos · {resumen}";
        if(!tituloLogroMisionVR)
        {
            tituloLogroMisionVR=RenglonMisionVR("QUÉ HICISTE BIEN",.150f,.0110f,Cian);
            logroMisionVR=RenglonMisionVR("",.115f,.0094f,Color.white,TextAnchor.UpperCenter);
            tituloMejoraMisionVR=RenglonMisionVR("QUÉ PUEDES MEJORAR",-.068f,.0110f,ColorObjetivo);
            mejoraMisionVR=RenglonMisionVR("",-.102f,.0094f,Color.white,TextAnchor.UpperCenter);
            exposicionMisionVR=RenglonMisionVR("",-.295f,.0095f,TextoSuave);
        }
        MostrarDetalleMisionVR(true);
        logroMisionVR.text=PartirInformeVR(m.Logro);
        mejoraMisionVR.text=PartirInformeVR(m.Mejora);
        exposicionMisionVR.text=$"Exposición alta {m.SegundosDeRiesgo:F0} s · Oxígeno mín. {m.OxigenoMinimo:F0} %";
    }

    TextMesh RenglonMisionVR(string contenido,float altura,float talla,Color color,TextAnchor ancla=TextAnchor.MiddleCenter)
    {
        var texto=TextoFichaVR(contenido,Vector3.zero,talla);
        texto.transform.SetParent(panelInformeVR,false);
        texto.transform.localPosition=new Vector3(0,altura,-.031f);
        texto.color=color;texto.anchor=ancla;
        return texto;
    }

    void MostrarDetalleMisionVR(bool visible)
    {
        if(!tituloLogroMisionVR)return;
        tituloLogroMisionVR.gameObject.SetActive(visible);
        logroMisionVR.gameObject.SetActive(visible);
        tituloMejoraMisionVR.gameObject.SetActive(visible);
        mejoraMisionVR.gameObject.SetActive(visible);
        exposicionMisionVR.gameObject.SetActive(visible);
    }

    static string PartirInformeVR(string texto)
    {
        const int ancho=42;
        var lineas=new StringBuilder(texto.Length+5);
        int columna=0;
        foreach(string palabra in texto.Split(' '))
        {
            if(columna>0)
            {
                if(columna+1+palabra.Length>ancho){lineas.Append('\n');columna=0;}
                else{lineas.Append(' ');columna++;}
            }
            lineas.Append(palabra);columna+=palabra.Length;
        }
        return lineas.ToString();
    }
}

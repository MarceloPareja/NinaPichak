using UnityEngine;

public partial class PaisajeFC
{
    static readonly string[] Lugares = { "", "Puesto del manglar", "Refugio de páramo", "Estación de guardabosques", "Mirador de lava" };
    static readonly Color Arena = new Color(.84f, .71f, .48f);
    static readonly Color Madera = new Color(.33f, .21f, .15f);
    static readonly Color Baranda = new Color(.49f, .32f, .19f);
    static readonly Color TechoRojo = new Color(.66f, .23f, .15f);
    public string PuntoDeInteres => Lugares[region];

    Vector2 Senda(float t)
    {
        var rumbo=(puntoBarrio-Inicio).normalized;
        var lado=new Vector2(rumbo.y,-rumbo.x);
        float curva=Mathf.Sin(t*Mathf.PI)*amplitudSenda*giroSenda;
        if(entradaPorFoco)curva+=Mathf.Sin(t*2*Mathf.PI)*sesgoSenda;
        return Vector2.Lerp(Inicio,puntoBarrio,t)+lado*curva;
    }

    bool CercaSenda(float x,float z,float ancho)
    {
        var p=new Vector2(x,z);
        for(int i=0;i<=22;i++)if((p-Senda(i/22f)).sqrMagnitude<ancho*ancho)return true;
        return false;
    }

    Vector3 SueloVisual(Vector2 punto)=>SueloVisual(punto.x,punto.y);

    void ConstruirRuta()
    {
        const int partes=74;
        for(int i=3;i<partes;i++)
        {
            Vector2 p=Senda(i/(float)partes), q=Senda((i+1)/(float)partes);
            Vector2 ortogonal=new Vector2(q.y-p.y,p.x-q.x).normalized*1.28f;
            var a=SueloVisual(p-ortogonal);var b=SueloVisual(q-ortogonal);
            var c=SueloVisual(p+ortogonal);var d=SueloVisual(q+ortogonal);
            if(Mathf.Min(a.y,b.y,c.y,d.y)<.25f)continue;
            Color color=Color.Lerp(Arena,new Color(.52f,.39f,.25f),.29f+.08f*Mathf.Sin(i));
            var arriba=Vector3.up*.075f;
            Tri(a+arriba,b+arriba,c+arriba,color);Tri(c+arriba,b+arriba,d+arriba,color);
        }

        GrupoDeBlender();
        for(int i=1;i<=5;i++)
        {
            var p=Senda(i/7f);var q=Senda(i/7f+.025f);
            var orilla=new Vector2(q.y-p.y,p.x-q.x).normalized*2.08f;
            var apoyo=p+(i%2==0?orilla:-orilla);
            var baliza=SueloVisual(apoyo);
            if(baliza.y<.36f||EnEdificio(apoyo.x,apoyo.y))continue;
            Bloque(baliza+Vector3.up*.40f,new Vector3(.14f,.8f,.14f),Madera);
            Bloque(baliza+Vector3.up*.77f,new Vector3(.17f,.16f,.17f),new Color(.98f,.70f,.28f));
        }

        var vector=Senda(.20f)-Senda(.12f);
        var hombro=new Vector2(vector.y,-vector.x).normalized*3.4f;
        var señal=SueloVisual(Senda(.12f)+hombro);
        var letrero=new GameObject("Señal del sendero");
        letrero.transform.SetParent(transform,false);
        letrero.transform.localPosition=señal+Vector3.up*1.55f;
        letrero.transform.localRotation=Quaternion.Euler(0,OrientacionEntrada,0);
        var txt=letrero.AddComponent<TextMesh>();
        txt.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.GetComponent<Renderer>().sharedMaterial=txt.font.material;
        txt.fontSize=56;txt.characterSize=.048f*GuardiaFC.FactorEscalaActivo;txt.anchor=TextAnchor.MiddleCenter;
        txt.color=new Color(1,.93f,.69f);txt.text=PuntoDeInteres;
    }
    Vector3 SueloVisual(float x, float z) => new Vector3(x, Piso(x, z) + .045f, z);

    void Tejar(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color)
    {
        Tri(a, c, b, color);
        Tri(a, d, c, color);
    }

    void Bloque(Vector3 p, Vector3 tamaño, Color color)
    {
        Vector3 r = tamaño * .5f;
        var a = p + new Vector3(-r.x, -r.y, -r.z);
        var b = p + new Vector3(r.x, -r.y, -r.z);
        var c = p + new Vector3(r.x, r.y, -r.z);
        var d = p + new Vector3(-r.x, r.y, -r.z);
        var fondo = Vector3.forward * tamaño.z;
        Tejar(a, b, c, d, color);
        Tejar(b, b + fondo, c + fondo, c, color * .84f);
        Tejar(a + fondo, a, d, d + fondo, color * .86f);
        Tejar(c + fondo, b + fondo, a + fondo, d + fondo, color * .75f);
        Tejar(d, c, c + fondo, d + fondo, color * 1.14f);
    }
}








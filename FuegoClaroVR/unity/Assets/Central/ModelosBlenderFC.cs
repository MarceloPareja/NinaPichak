using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class PaisajeFC
{
    enum ModeloBlender { ArbolBlender, PinoBlender, CasaBlender, PozoBlender, BarrilBlender }
    struct CaraBlender
    {
        public Color color;
        public Vector3 a, b, c;
    }

    static readonly Dictionary<ModeloBlender, CaraBlender[]> Modelos = new Dictionary<ModeloBlender, CaraBlender[]>();

    void ColocarModelo(ModeloBlender modelo, Vector3 posicion, float altura, float grados)
    {
        if (!Modelos.TryGetValue(modelo, out var caras))
        {
            var asset = Resources.Load<TextAsset>("ModelosBlender/" + modelo);
            using var lector = new BinaryReader(new MemoryStream(asset.bytes));
            caras = new CaraBlender[lector.ReadInt32()];
            for (int i = 0; i < caras.Length; i++)
                caras[i] = new CaraBlender
                {
                    color = new Color(lector.ReadSingle(), lector.ReadSingle(), lector.ReadSingle()),
                    a = LeerVector(lector), b = LeerVector(lector), c = LeerVector(lector)
                };
            Modelos[modelo] = caras;
        }
        var rotacion = Quaternion.Euler(0, grados, 0);
        bool esPino=modelo==ModeloBlender.PinoBlender;
        if(esPino||modelo==ModeloBlender.ArbolBlender)SombraVegetal(posicion,altura*(esPino?.34f:.42f));
        foreach (var cara in caras)
            Tri(posicion + rotacion * cara.a * altura, posicion + rotacion * cara.b * altura,
                posicion + rotacion * cara.c * altura, modelo==ModeloBlender.CasaBlender ? TinteCasa(cara.color) :
                esPino ? TintePino(cara.color) : cara.color);
    }

    static Color TintePino(Color original)
    {
        if(original.g<=original.r*1.12f||original.g<=original.b*1.12f)return original;
        return Color.Lerp(new Color(.17f,.36f,.24f),new Color(.49f,.67f,.35f),Mathf.InverseLerp(.15f,1,original.g));
    }

    static readonly Color[] Fachadas =
    {
        Color.gray, new Color(.43f,.67f,.49f), new Color(.74f,.46f,.22f),
        new Color(.47f,.35f,.19f), new Color(.80f,.74f,.60f)
    };
    static readonly Color[] Cubiertas =
    {
        Color.gray, new Color(.14f,.43f,.48f), new Color(.63f,.20f,.095f),
        new Color(.22f,.31f,.12f), new Color(.32f,.40f,.54f)
    };

    Color TinteCasa(Color original)
    {
        if (original.r > .7f && original.g > .55f && original.b < .08f)
            return Fachadas[region];
        if(original.r > .15f && original.g < .06f && original.b < .045f)
            return Cubiertas[region] * Mathf.Lerp(.55f, 1.36f, original.r / .80f);
        if(region==4 && original.r > .38f && original.g > .16f && original.g < .30f && original.b < .06f)
            return new Color(.29f,.26f,.25f);
        return original;
    }

    static Vector3 LeerVector(BinaryReader lector) => new Vector3(lector.ReadSingle(), lector.ReadSingle(), lector.ReadSingle());

    void GrupoDeBlender()
    {
        var rumbo=(puntoBarrio-Inicio).normalized;
        var ladoCasa=new Vector2(rumbo.y,-rumbo.x);
        var puntoCasa=BuscarSuelo(Senda(.31f)+ladoCasa*R(7,12),Radio-13);
        if(CercaSenda(puntoCasa.x,puntoCasa.y,4.2f))
            puntoCasa=BuscarSuelo(Senda(.34f)-ladoCasa*9,Radio-13);
        var casa=SueloVisual(puntoCasa);
        if(casa.y>.62f && !CercaSenda(puntoCasa.x,puntoCasa.y,3.65f))
        {
            casa.y+=.12f;
            ViviendaBlender(casa,5.4f,OrientacionEntrada+R(-24,24));
            var patio=SueloVisual(puntoCasa-ladoCasa*3.24f-rumbo*3.7f);
            if(patio.y>.65f)ColocarModelo(ModeloBlender.PozoBlender,patio,2.1f,OrientacionEntrada);
            for(int i=0;i<3;i++)
            {
                var barril=SueloVisual(puntoCasa+ladoCasa*(2.9f+i*.69f)-rumbo*2f);
                if(barril.y>.55f)ColocarModelo(ModeloBlender.BarrilBlender,barril,.81f,i*33);
            }
        }
        for (int i = 0; i < 32; i++)
        {
            float lado = i % 2 == 0 ? -1 : 1;
            var borde=Senda(.07f+i*.027f)+ladoCasa*lado*(5.5f+i%5*2.7f)+rumbo*R(-1.4f,1.4f);
            float x=borde.x,z=borde.y;
            if(EnEdificio(x,z) || CercaSenda(x,z,3f) || (borde-puntoBarrio).sqrMagnitude<19*19 || (borde-puntoCasa).sqrMagnitude<36)continue;
            var p = SueloVisual(x, z) - Vector3.up * .1f;
            if (p.y < .4f) continue;
            bool caducifolio = i % 4 == 0;
            float altura = region == 4 ? R(3.1f,5.9f) : R(3.7f,7.9f);
            if (region == 2 || caducifolio)
                ColocarModelo(caducifolio ? ModeloBlender.ArbolBlender : ModeloBlender.PinoBlender, p, altura, R(0,360));
            else
                Arbol(p, altura, R(0,6.28f), false, true);
        }
    }
}





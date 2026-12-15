using UnityEngine;

public partial class PaisajeFC
{
    internal enum Suministro { Nada, Pala, Mascarilla, Agua, Manguera }
    readonly Vector3[] puntosEquipo=new Vector3[5];
    Interior baseIntervencion;
    Transform palaColgada, mascaraGuardada;
    internal bool TieneBase=>baseIntervencion!=null;
    internal Vector3 TuboManguera=>puntosEquipo[(int)Suministro.Manguera];
    internal Vector3 EntradaBase=>baseIntervencion.Mundo(new Vector3(0,0,-baseIntervencion.fondo*.5f-2.5f));
    internal Vector2 PlanoDeBase=>new Vector2(EntradaBase.x,EntradaBase.z);

    void ConstruirBaseIntervencion()
    {
        if(!hayFuego)return;
        Vector2 lejos=(Inicio-claroFuego).normalized;
        float mejor=float.PositiveInfinity;
        Vector2 parcela=Inicio;
        for(int banda=0;banda<6;banda++)
        for(int j=0;j<12;j++)
        {
            Vector2 pos=Inicio+RotarRumbo(lejos,j*30f)*(9+banda*4.5f);
            if(Vector2.Distance(pos,claroFuego)<34||pos.magnitude>Radio-12||CercaSenda(pos.x,pos.y,3.6f)||!ClaroSeco(pos))continue;
            float costo=Vector2.Distance(pos,Inicio)+Mathf.Abs(Piso(pos.x,pos.y)-Piso(Inicio.x,Inicio.y))*2;
            if(costo>=mejor)continue;
            parcela=pos;mejor=costo;
        }
        if(!float.IsPositiveInfinity(mejor))
        {
            Vector2 salida=parcela-Inicio;
            ViviendaBlender(SueloVisual(parcela),5.4f,Mathf.Atan2(salida.x,salida.y)*Mathf.Rad2Deg);
            baseIntervencion=interiores[interiores.Count-1];
        }
        else
        {
            foreach(var casa in interiores)
            {
                Vector2 p=new Vector2(casa.pie.x,casa.pie.z);
                float distancia=Vector2.Distance(p,claroFuego);
                if(distancia<34)continue;
                float costo=Vector2.Distance(p,Inicio);
                if(costo>=mejor)continue;
                mejor=costo;baseIntervencion=casa;
            }
        }
        if(!TieneBase)return;

        var baseCasa=baseIntervencion;
        float x=baseCasa.ancho*.5f,z=baseCasa.fondo*.5f;
        var cian=new Color(.18f,.78f,.67f);
        var azul=new Color(.22f,.65f,.87f);
        var acero=new Color(.60f,.77f,.78f);
        var negro=new Color(.07f,.12f,.14f);
        var blanco=new Color(.90f,.97f,.96f);
        var giro=baseCasa.giro;
        Pieza(baseCasa,new Vector3(0,2.31f,-z-.22f),new Vector3(2.49f,.38f,.11f),negro);
        RotuloOperativo("BASE DE APOYO",baseCasa.Mundo(new Vector3(0,2.31f,-z-.29f)),giro,.022f,blanco);
        for(int s=-1;s<=1;s+=2)
            Pieza(baseCasa,new Vector3(s*(baseCasa.acceso*.5f+.13f),1.02f,-z-.15f),new Vector3(.11f,1.53f,.08f),cian);

        Vector3 posaPala=new Vector3(-x+.61f,.22f,-z+.77f);
        Vector3 soportePala=new Vector3(-x+.43f,1.13f,posaPala.z+.38f);
        Pieza(baseCasa,soportePala,new Vector3(.095f,1.78f,1.20f),negro);
        Pieza(baseCasa,soportePala+new Vector3(.083f,.37f,0),new Vector3(.08f,.098f,1.18f),cian);
        Pieza(baseCasa,soportePala+new Vector3(.075f,-.83f,0),new Vector3(.23f,.09f,1.18f),acero);
        palaColgada=EquipoOperativoFC.Modelo("Pala",transform,baseCasa.Mundo(posaPala),giro*Quaternion.Euler(0,81,0),1.48f);
        EquipoOperativoFC.Modelo("Azadon",transform,baseCasa.Mundo(posaPala+Vector3.forward*.42f),giro*Quaternion.Euler(0,85,0),1.28f);
        EquipoOperativoFC.Modelo("Rastrillo",transform,baseCasa.Mundo(posaPala+Vector3.forward*.82f),giro*Quaternion.Euler(0,85,0),1.27f);
        puntosEquipo[(int)Suministro.Pala]=palaColgada?palaColgada.localPosition+Vector3.up*.80f:baseCasa.Mundo(posaPala);
        RotuloOperativo("PALA",baseCasa.Mundo(posaPala+new Vector3(.06f,1.63f,0)),giro*Quaternion.Euler(0,-90,0),.018f,blanco);

        Vector3 mesa=new Vector3(x-.47f,.84f,-z+.74f);
        Pieza(baseCasa,mesa,new Vector3(.56f,.12f,.65f),negro,true);
        Pieza(baseCasa,mesa+Vector3.up*.076f,new Vector3(.52f,.049f,.65f),acero*.61f);
        puntosEquipo[(int)Suministro.Mascarilla]=baseCasa.Mundo(mesa+new Vector3(-.026f,.247f,0));
        mascaraGuardada=MascarillaVisualFC.Crear(transform,puntosEquipo[(int)Suministro.Mascarilla],
            giro*Quaternion.Euler(-9,-82,0),MaterialDeSuministro());
        RotuloOperativo("MASCARILLA",baseCasa.Mundo(mesa+new Vector3(-.15f,.56f,0)),giro*Quaternion.Euler(0,90,0),.0175f,blanco);

        Vector3 agua=new Vector3(-x*.47f,1.07f,z*.64f);
        for(int i=-1;i<=1;i++)
        {
            Vector3 botella=agua+Vector3.right*i*.20f;
            Pieza(baseCasa,botella,new Vector3(.14f,.30f,.14f),azul);
            Pieza(baseCasa,botella+Vector3.up*.17f,new Vector3(.085f,.07f,.085f),blanco);
        }
        puntosEquipo[(int)Suministro.Agua]=baseCasa.Mundo(agua);
        RotuloOperativo("AGUA PARA BEBER",baseCasa.Mundo(agua+new Vector3(0,.35f,-.10f)),giro,.015f,blanco);

        Vector3 tubo=new Vector3(x+.61f,.62f,-z-.54f);
        puntosEquipo[(int)Suministro.Manguera]=baseCasa.Mundo(tubo+Vector3.back*.25f);
        Pieza(baseCasa,tubo-Vector3.up*.23f,new Vector3(.16f,.93f,.16f),acero);
        Pieza(baseCasa,tubo-Vector3.forward*.08f,new Vector3(.24f,.20f,.41f),acero);
        Pieza(baseCasa,tubo+Vector3.up*.20f,new Vector3(.37f,.072f,.24f),new Color(.83f,.28f,.17f));
        Pieza(baseCasa,tubo-Vector3.up*.50f,new Vector3(.45f,.17f,.39f),negro);
        EquipoOperativoFC.Modelo("Carretilla",transform,baseCasa.Mundo(new Vector3(-x-1.28f,.05f,-z+.36f)),giro*Quaternion.Euler(0,30,0),.68f);
        RotuloOperativo("TOMA DE MANGUERA",baseCasa.Mundo(tubo+new Vector3(0,.67f,-.36f)),giro,.015f,blanco);
    }

    Material materialSuministro;
    Material MaterialDeSuministro()
    {
        if(!materialSuministro)materialSuministro=new Material(Resources.Load<Shader>("EquipoFacetado"));
        return materialSuministro;
    }

    void RotuloOperativo(string texto,Vector3 p,Quaternion giro,float talla,Color color)
    {
        var placa=new GameObject(texto);
        placa.transform.SetParent(transform,false);
        placa.transform.SetLocalPositionAndRotation(p,giro);
        var label=placa.AddComponent<TextMesh>();
        label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.GetComponent<Renderer>().sharedMaterial=label.font.material;
        label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;
        label.fontSize=48;label.characterSize=talla*GuardiaFC.FactorEscalaActivo;label.color=color;
    }

    internal Suministro SuministroCercano(Ray vista,Vector3 jugador,bool pala,bool mascara,bool manguera)
    {
        if(!TieneBase)return Suministro.Nada;
        bool dentro=baseIntervencion.Dentro(baseIntervencion.Local(jugador));
        Suministro elegir=Suministro.Nada;
        float menor=float.PositiveInfinity;
        for(int i=1;i<puntosEquipo.Length;i++)
        {
            var s=(Suministro)i;
            if(s==Suministro.Pala&&(pala||!palaColgada)||s==Suministro.Mascarilla&&mascara||s==Suministro.Manguera&&manguera)continue;
            if(dentro==(s==Suministro.Manguera))continue;
            var p=transform.TransformPoint(puntosEquipo[i]);
            var dir=p-vista.origin;
            float d=dir.magnitude;
            if(d>2.8f||d<.01f)continue;
            float ang=Vector3.Dot(vista.direction,dir/d);
            if(ang<.57f&&d>1.04f)continue;
            float valor=d+(1-ang)*3.2f;
            if(valor<menor){menor=valor;elegir=s;}
        }
        return elegir;
    }

    internal void RetirarSuministro(Suministro cual)
    {
        if(cual==Suministro.Pala&&palaColgada)palaColgada.gameObject.SetActive(false);
        if(cual==Suministro.Mascarilla&&mascaraGuardada)mascaraGuardada.gameObject.SetActive(false);
    }
}

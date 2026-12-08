using UnityEngine;

readonly struct TramoZanjaFC
{
    public readonly int X,Z;
    public readonly bool Vertical;
    public TramoZanjaFC(int x,int z,bool vertical){X=x;Z=z;Vertical=vertical;}
    public Vector2Int A=>new Vector2Int(X,Z);
    public Vector2Int B=>A+(Vertical?Vector2Int.up:Vector2Int.right);
    public Vector2 Inicio=>EnMetros(A);
    public Vector2 Fin=>EnMetros(B);
    public Vector2 Centro=>(Inicio+Fin)*.5f;
    public int Clave=>1+X+Z*(PropagacionFC.Lado+1)+(Vertical?(PropagacionFC.Lado+1)*(PropagacionFC.Lado+1):0);

    public static TramoZanjaFC Desde(Vector2 p)
    {
        Vector2 f=(p+Vector2.one*PaisajeFC.Radio)/PropagacionFC.Paso;
        int x=Mathf.FloorToInt(f.x),z=Mathf.FloorToInt(f.y);
        int ejeX=Mathf.RoundToInt(f.x),ejeZ=Mathf.RoundToInt(f.y);
        return Mathf.Abs(f.x-ejeX)<=Mathf.Abs(f.y-ejeZ)
            ?new TramoZanjaFC(ejeX,z,true):new TramoZanjaFC(x,ejeZ,false);
    }

    static Vector2 EnMetros(Vector2Int p)=>(Vector2)p*PropagacionFC.Paso-Vector2.one*PaisajeFC.Radio;
}

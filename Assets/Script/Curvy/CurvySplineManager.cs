using FluffyUnderware.Curvy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CurvySplineManager : MonoBehaviour
{
    public static CurvySplineManager instance;
    public List<CurvySpline> SplineWalk;
    public List<CurvySpline> SplineFly;
    public List<CurvySpline> SplineSwim;
    public void Awake()
    {
        instance = this;
        if(SplineFly==null)
        {
            SplineFly = new List<CurvySpline>();
        }
        if (SplineWalk == null)
        {
            SplineWalk = new List<CurvySpline>();
        }
        if (SplineSwim == null)
        {
            SplineSwim = new List<CurvySpline>();
        }
    }
    // Start is called before the first frame update
    
    public Dictionary<enemyType, List<CurvySpline>> allSplines;
    
    void Start()
    {
        allSplines= new Dictionary<enemyType, List<CurvySpline>>();
        allSplines[enemyType.walk]=SplineWalk;
        allSplines[enemyType.fly] = SplineFly;
        allSplines[enemyType.swim] = SplineSwim;
    }
    // Update is called once per frame
   
    public CurvySpline GetCurvySpline(int index,enemyType typeSpline)
    {
        CurvySpline spline = allSplines[typeSpline][index];
        return spline;
    }
}

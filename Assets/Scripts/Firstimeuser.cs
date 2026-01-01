using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class Firstimeuser : MonoBehaviour
{	
	public int IsFirst; 
	 
    void Start()
    {
        IsFirst = PlayerPrefs.GetInt("IsFirst");
    }
	
   public GameLevelData levelData;
	
   public void ClearGameData()
   {
	   
	   if (IsFirst == 0) 
        {
            //Do stuff on the first time
            DataSaver.ClearGameData(levelData);			
            PlayerPrefs.SetInt("IsFirst", 1);
			
        } else { 
            //Do stuff other times
            Debug.Log("welcome again!");
        }
	   
   }
}

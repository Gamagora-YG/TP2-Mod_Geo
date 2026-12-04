using System;
using System.IO;
using UnityEngine;

public class OFFReader : MonoBehaviour
{

    private int nbVert = 0;
    private int nbTri = 0;

    private Vector3[] vertices;
    private Vector3[] norms;
    private int[] tris;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        this.ReadOFF();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ReadOFF()
    {

        string[] lines = File.ReadAllLines(@".\Assets\Entry\entry.off");

        if (lines[0] == "OFF")
        {

            string[] param = lines[1].Split(' ');

            this.nbVert = int.Parse(param[0]);
            this.nbTri = int.Parse(param[1]);

            this.vertices = new Vector3[this.nbVert];
            this.tris = new int[this.nbTri * 3];

            for (int i = 0; i < this.nbVert; i++)
            {

                string[] coord = lines[2 + i].Split(' ');

                //this.vertices[i] = new Vector3(float.Parse(coord[0]), float.Parse(coord[1]), float.Parse(coord[2]));

                Debug.Log(float.Parse(coord[0], System.Globalization.CultureInfo.InvariantCulture));

            }

        }
        else
        {

            return;

        }

    }

}

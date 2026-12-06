using System;
using System.Drawing;
using System.IO;
using UnityEngine;

public class OFFReader : MonoBehaviour
{

    protected MeshFilter MeshFilter;
    protected Mesh Mesh;

    private int nbVert = 0;
    private int nbTri = 0;

    private Vector3[] vertices;
    private Vector3[] norms;
    private int[] tris;

    private float normFactor = 0.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        this.ReadOFF(); // Exercice 1.

        if (this.vertices != null && this.tris != null)
        {

            this.NormalizeMesh(); // Exercice 3.

            this.CenterMesh(); // Exercice 2.

            this.GenerateMesh();
            
        }

    }


    // Reading of the Entry File.
    private void ReadOFF()
    {

        string[] lines = File.ReadAllLines(@".\Assets\Entry\entry.off"); // We extract every lines from Entry file.

        if (lines[0] == "OFF" || lines[0] == "OFF ") // Check file Format.
        {

            string[] param = lines[1].Split(' '); // Extract Parameters of the .off.

            if (param.Length == (param[param.Length - 1] == "" ? 4 : 3)) // Check line format. (Taking endline space into consideration)
            {

                this.nbVert = int.Parse(param[0]);
                this.nbTri = int.Parse(param[1]);

                this.vertices = new Vector3[this.nbVert];
                this.tris = new int[this.nbTri * 3];

                for (int i = 0; i < this.nbVert; i++) // We process all lines describing vertices.
                {

                    string[] coord = lines[2 + i].Split(' '); // Extract Coordinates of the current vertice.

                    if (coord.Length != (coord[coord.Length - 1] == "" ? 4 : 3)) // Check line format. (Taking endline space into consideration)
                    {

                        Debug.Log("Incorrect number of coordinates at Line " + (3 + i) + " of Entry File !");

                        return;

                    }

                    float coordX = (float)double.Parse(coord[0], System.Globalization.NumberFormatInfo.InvariantInfo);
                    float coordY = (float)double.Parse(coord[1], System.Globalization.NumberFormatInfo.InvariantInfo);
                    float coordZ = (float)double.Parse(coord[2], System.Globalization.NumberFormatInfo.InvariantInfo);

                    // We retrieve the greatest absolute value among every coordinate for the later normalization step.
                    if (Mathf.Abs(coordX) > this.normFactor)
                    {

                        this.normFactor = Mathf.Abs(coordX);
                        
                    }
                    if (Mathf.Abs(coordY) > this.normFactor)
                    {

                        this.normFactor = Mathf.Abs(coordY);
                        
                    }
                    if (Mathf.Abs(coordZ) > this.normFactor)
                    {

                        this.normFactor = Mathf.Abs(coordZ);

                    }

                    this.vertices[i] = new Vector3(coordX, coordY, coordZ);

                }

                for (int i = 0; i < this.nbTri; i++) // We process all lines describing triangles.
                {

                    string[] indxs = lines[2 + this.nbVert + i].Split(" "); // Extract Indexes of the current triangle.

                    if (indxs.Length != (indxs[indxs.Length - 1] == "" ? 5 : 4)) // Check line format. (Taking endline space into consideration)
                    {

                        Debug.Log("Incorrect number of indexes at Line " + (3 + this.nbVert + i) + " of Entry File !");

                        return;

                    }

                    this.tris[i * 3 + 0] = int.Parse(indxs[1]);
                    this.tris[i * 3 + 1] = int.Parse(indxs[2]);
                    this.tris[i * 3 + 2] = int.Parse(indxs[3]);

                }

                Debug.Log("Entry File has been successfully read !");

                return;

            }
            else
            {

                Debug.Log("Incorrect number of parameters at Line 2 of Entry File !");

                return;

            }

        }
        else
        {

            Debug.Log("Entry File not of .off format !");

            return;

        }

    }
    // Creation of the Mesh Object.
    private void GenerateMesh()
    {

        this.Mesh = new Mesh();
        this.Mesh.name = "EntryMesh";

        this.Mesh.vertices = this.vertices;
        this.Mesh.triangles = this.tris;

        this.Mesh.RecalculateNormals();
        this.Mesh.RecalculateBounds();

        this.MeshFilter = this.gameObject.AddComponent<MeshFilter>();
        this.MeshFilter.mesh = this.Mesh;

    }
    // Define Center of Mass of the Mesh according to its vertices then Center said Mesh.
    private void CenterMesh()
    {

        Vector3 center = this.vertices[0];

        for (int i = 1; i < this.nbVert; i++)
        {

            center += this.vertices[i];
            
        }

        center = center / this.nbVert;

        for (int i = 0; i < this.nbVert; i++)
        {

            this.vertices[i] -= center;
            
        }

    }
    private void NormalizeMesh()
    {

        for (int i = 0; i < this.nbVert; i++)
        {

            this.vertices[i].x /= this.normFactor;
            this.vertices[i].y /= this.normFactor;
            this.vertices[i].z /= this.normFactor;

        }

    }

}
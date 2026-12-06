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

            this.CalculateNorms(); // Exercice 4.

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
        this.Mesh.normals = this.norms; // Exercice 4.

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
    // Scale every coordinate between -1 and 1 according to the greatest coordinate absolute value defined earlier. This way, the mesh size is normalized.
    private void NormalizeMesh()
    {

        for (int i = 0; i < this.nbVert; i++)
        {

            this.vertices[i].x /= this.normFactor;
            this.vertices[i].y /= this.normFactor;
            this.vertices[i].z /= this.normFactor;

        }

    }
    // Calculate the normal of a triangle according to its vertices.
    private Vector3 CalculateTriNorm(Vector3 verticeA,  Vector3 verticeB, Vector3 verticeC)
    {

        Vector3 sideAB = verticeB - verticeA;
        Vector3 sideAC = verticeC - verticeA;

        return Vector3.Cross(sideAB, sideAC).normalized;

    }
    // Calculate Normals of every Vertice of our Mesh.
    private void CalculateNorms()
    {

        this.norms = new Vector3[this.nbVert];

        for (int i = 0; i < this.nbTri; i++) // For every of our triangles...
        {

            // ... We retrieve the indexes of the 3 vertices in their own array...
            int index1 = this.tris[i * 3];
            int index2 = this.tris[i * 3 + 1];
            int index3 = this.tris[i * 3 + 2];

            // ... We calculate the normal of the current triangle...
            Vector3 triNorm = this.CalculateTriNorm(this.vertices[index1], this.vertices[index2], this.vertices[index3]);

            // ... And sum it to the normal of each of its vertices. (Vertice index and its normal index might be the same in both arrays)
            this.norms[index1] += triNorm;
            this.norms[index2] += triNorm;
            this.norms[index3] += triNorm;

        }

        //We normalize each normal for them to be a normalized average of each of the triangle normals using them.
        for (int i = 0; i < this.nbVert; i++)
        {

            this.norms[i].Normalize();
            
        }

    }

}
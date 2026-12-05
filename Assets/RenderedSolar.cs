using UnityEngine;
using System.Collections.Generic;

public class RenderedSolar : MonoBehaviour
{
    [System.Serializable]
    public class Planet
    {
        public string planetName;
        public Mesh mesh;
        public Material material;
        public float radius;
        public float pivotSpeed;
        public float orbitSpeed;

        public Vector3 orbitOffset;
    }
    public List<Planet> planets = new List<Planet>();

    void Update()
    {
        foreach (Planet planet in planets)
        {
            DrawPlanet(planet);
        }
        void DrawPlanet(Planet planet)
        {
            // Scale 
            Matrix4x4 scale = Matrix4x4.Scale(Vector3.one * planet.radius);

            //rotation for Z-axis
            float pivotAngle = planet.pivotSpeed * Time.time;

            Quaternion pivotRotation = Quaternion.Euler(0f, 0f, pivotAngle * Mathf.Rad2Deg);

            Matrix4x4 pivot = Matrix4x4.Rotate(pivotRotation);

            // translation
            Matrix4x4 translation = Matrix4x4.Translate(planet.orbitOffset);

            // rotation for Y-axis
            float orbitAngle = planet.orbitSpeed * Time.time;
            Quaternion orbitRotation = Quaternion.Euler(0f, 0f, orbitAngle * Mathf.Rad2Deg);

            Matrix4x4 orbit = Matrix4x4.Rotate(orbitRotation);

            // combining both transformations

            Matrix4x4 matrix = orbit * translation * pivot * scale;

            // Drawing planet 

            Graphics.DrawMesh(planet.mesh, matrix, planet.material, 0);





        }
    }
}


  



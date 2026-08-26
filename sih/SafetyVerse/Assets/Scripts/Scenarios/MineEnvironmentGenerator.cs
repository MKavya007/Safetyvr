using UnityEngine;

namespace SafetyVerse.Scenarios
{
    /// <summary>
    /// Generates a simple mine environment using Unity primitives if a prefab is not provided.
    /// Helpful for the basic prototype requested.
    /// </summary>
    public class MineEnvironmentGenerator : MonoBehaviour
    {
        public Material wallMaterial;
        public Material floorMaterial;
        
        public void GenerateEnvironment()
        {
            // Floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.transform.parent = this.transform;
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(1, 1, 1); // 10x10 meters
            if (floorMaterial) floor.GetComponent<Renderer>().material = floorMaterial;
            
            // Left Wall
            GameObject leftWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leftWall.transform.parent = this.transform;
            leftWall.transform.localPosition = new Vector3(-5f, 2.5f, 0);
            leftWall.transform.localScale = new Vector3(1, 5, 10);
            if (wallMaterial) leftWall.GetComponent<Renderer>().material = wallMaterial;
            
            // Right Wall
            GameObject rightWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rightWall.transform.parent = this.transform;
            rightWall.transform.localPosition = new Vector3(5f, 2.5f, 0);
            rightWall.transform.localScale = new Vector3(1, 5, 10);
            if (wallMaterial) rightWall.GetComponent<Renderer>().material = wallMaterial;

            // Simple Machine Placeholder
            GameObject machine = GameObject.CreatePrimitive(PrimitiveType.Cube);
            machine.transform.parent = this.transform;
            machine.transform.localPosition = new Vector3(0, 1, 2);
            machine.transform.localScale = new Vector3(2, 2, 3);
            machine.GetComponent<Renderer>().material.color = Color.gray;

            Debug.Log("Mine Environment Generated using primitives.");
        }
    }
}

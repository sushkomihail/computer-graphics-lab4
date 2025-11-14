using System.Globalization;
using OpenTK.Mathematics;

namespace lab4.Objects
{
    public static class ObjectParser
    {
        public static void Parse(string path, out Vertex[] vertices, out uint[] indices)
        {
            List<Vector3> positions = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<Vector2> texCoords = new List<Vector2>();

            List<Vertex> verticesList = new List<Vertex>();
            List<uint> indicesList = new List<uint>();
            
            string? line;
            StreamReader reader = new StreamReader(path);

            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split([' '], StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0) continue;

                switch (parts[0])
                {
                    case "v":
                        positions.Add(new Vector3(
                            float.Parse(parts[1], CultureInfo.InvariantCulture),
                            float.Parse(parts[2], CultureInfo.InvariantCulture),
                            float.Parse(parts[3], CultureInfo.InvariantCulture)
                        ));
                        break;
                    case "vn":
                        normals.Add(new Vector3(
                            float.Parse(parts[1], CultureInfo.InvariantCulture),
                            float.Parse(parts[2], CultureInfo.InvariantCulture),
                            float.Parse(parts[3], CultureInfo.InvariantCulture)
                        ));
                        break;
                    case "vt":
                        texCoords.Add(new Vector2(
                            float.Parse(parts[1], CultureInfo.InvariantCulture),
                            float.Parse(parts[2], CultureInfo.InvariantCulture)
                        ));
                        break;
                    case "f":
                        for (int i = 1; i < parts.Length; i++)
                        {
                            string[] faceVertexProps = parts[i].Split('/');

                            int vertexIndex = int.Parse(faceVertexProps[0]) - 1;
                            int texCoordIndex = -1;
                            int normalIndex = -1;

                            if (faceVertexProps.Length > 1 && !string.IsNullOrEmpty(faceVertexProps[1]))
                            {
                                texCoordIndex = int.Parse(faceVertexProps[1]) - 1;
                            }

                            if (faceVertexProps.Length > 2 && !string.IsNullOrEmpty(faceVertexProps[2]))
                            {
                                normalIndex = int.Parse(faceVertexProps[2]) - 1;
                            }

                            Vertex vertex = new Vertex(
                                positions[vertexIndex],
                                normalIndex >= 0 ? normals[normalIndex] : Vector3.Zero,
                                texCoordIndex >= 0 ? texCoords[texCoordIndex] : Vector2.Zero
                            );

                            verticesList.Add(vertex);
                            indicesList.Add((uint)(verticesList.Count - 1));
                        }
                        break;
                }
            }

            vertices = verticesList.ToArray();
            indices = indicesList.ToArray();
        }
    }
}

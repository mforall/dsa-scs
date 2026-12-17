//Create a set of Vertices
using SWD6._3B_Graph_Datastructure;

List<Vertex> graph_V = new List<Vertex>();

Vertex A = new Vertex("A");
graph_V.Add(A);

Vertex B = new Vertex("B");
graph_V.Add(B);

Vertex C = new Vertex("C");
graph_V.Add(C);

Vertex D = new Vertex("D");
graph_V.Add(D);

//Create a set of Edges
List<Edge> graph_E = new List<Edge>();
Edge AB = new Edge(A,B);
graph_E.Add(AB);

Edge AC = new Edge(A, C);
graph_E.Add(AC);

Edge BC = new Edge(B, C);
graph_E.Add(BC);

Edge CD = new Edge(C, D);
graph_E.Add(CD);

Edge DC = new Edge(D, C); //Test that duplicate edge is not included
graph_E.Add(DC);

Edge DZ = new Edge(D, new Vertex("Z")); //Test that an edge with an invalid veretx is excluded
graph_E.Add(DZ);

//Create a Graph DataStructure based on the set of vertices & the set of edges
AdjacenciesList_Graph G = new AdjacenciesList_Graph(graph_V,graph_E);

//Print the graph data
Console.WriteLine(G);

Console.ReadKey(); //pause before proceeding

//For every Vertex, print the Degree & Adjacencies
foreach(Vertex v in G.GetVertices())
{
    //Print the vertex label & its degree
    Console.WriteLine($"Vertex {v}\tDegree:{G.Degree(v)}\nAdjacencies: {String.Join(",", G.GetAdjacencies(v))}\n\n");
}

Console.ReadLine();

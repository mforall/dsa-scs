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

//Create a Graph DataStructure based on the set of vertices & the set of edges
iGraph G = new AdjacenciesList_Graph(graph_V,graph_E);

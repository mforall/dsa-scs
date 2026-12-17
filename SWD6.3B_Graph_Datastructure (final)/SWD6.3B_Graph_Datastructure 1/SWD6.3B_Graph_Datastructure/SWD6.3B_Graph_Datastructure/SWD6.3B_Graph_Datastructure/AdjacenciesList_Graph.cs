using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3B_Graph_Datastructure
{
    /// <summary>
    /// Graph Datastructure represented via an Adjacencies List
    /// </summary>
    internal class AdjacenciesList_Graph : iGraph
    {
        //Adjacencies List used to store Vertices & their adjacencies
        //based on the set of vertices & edges used to build the graph
        private Dictionary<Vertex, List<Vertex>> adjacencies_list 
                            = new Dictionary<Vertex, List<Vertex>>();

        private List<Edge> graphEdges = new List<Edge>();


        //Creates a graph based on a given set of vertices & edges
        public AdjacenciesList_Graph(List<Vertex> vertices, List<Edge> edges)
        {
            //Add Keys i.e. Vertices to the Dictionary i..e Adjacency List
            foreach (Vertex v in vertices)
            {
                //Check that the vertex is valid & unique
                if (v != null && !adjacencies_list.ContainsKey(v))
                {
                    //Add the current vertex to the adjacencies list
                    adjacencies_list.Add(v, new List<Vertex>());

                }
            }

            //Add Values i.e. Adjacent Vertcies based on Edges to the Dictionary i.e. Adjacency List
            foreach (Edge current_edge in edges)
            {
                //Extract the vertices at each end of the edge
                Vertex v = current_edge.v;
                Vertex u = current_edge.u;

                //Check that both vertices are present in the graph
                if (adjacencies_list.ContainsKey(v) && adjacencies_list.ContainsKey(u))
                {
                    //Check that vertex u is not already an adjacency of vertex v
                    if (!adjacencies_list[v].Contains(u))
                    {
                        //Add vertex u as an adjacency of vertex v
                        adjacencies_list[v].Add(u);
                    }

                    //Check that vertex v is not already an adjacency of vertex u --> needed for undirected graph
                    if (!adjacencies_list[u].Contains(v))
                    {
                        //Add vertex v as an adjacency of vertex u --> needed for undirected graph
                        adjacencies_list[u].Add(v);
                    }

                    //Add the edge to the list of edges
                    this.graphEdges.Add(current_edge);
                }

            }
        }

        public int Degree(Vertex v)
        {
            //Check that the vertex is valid
            if (v != null && adjacencies_list.ContainsKey(v))
            {
                return adjacencies_list[v].Count;
            }
            else
            {
                throw new InvalidOperationException($"Invalid Vertex {v.Label}");
            }
        }

        public List<Vertex> GetAdjacencies(Vertex v)
        {
            //Check that the vertex is valid
            if (v != null && adjacencies_list.ContainsKey(v))
            {
                return adjacencies_list[v];
            }
            else
            {
                throw new InvalidOperationException($"Invalid Vertex {v.Label}");
            }
        }

        public bool IsAdjacent(Vertex v, Vertex u)
        {
            //Check that the vertex is valid
            if (v != null && u!=null && adjacencies_list.ContainsKey(v) && adjacencies_list.ContainsKey(u))
            {
                return adjacencies_list[v].Contains(u);
            }
            else
            {
                throw new InvalidOperationException($"Invalid Vertices {v.Label}, {u.Label}");
            }
        }

        public Vertex[] GetVertices()
        {
            return adjacencies_list.Keys.ToArray();
        }


        public override string ToString()
        {
            string graph_data = "Graph G\nVertices: " + String.Join(",", GetVertices());
            graph_data += "\nEdges : " + String.Join(",",this.graphEdges)+"\n\n";
            return graph_data;
        }
    }
}

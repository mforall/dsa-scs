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


        //Creates a graph based on a given set of vertices & edges
        public AdjacenciesList_Graph(List<Vertex> vertcies, List<Edge> edges) 
        { 
        }

        public int Degree(Vertex v)
        {
            throw new NotImplementedException();
        }

        public List<Vertex> GetAdjacencies(Vertex v)
        {
            throw new NotImplementedException();
        }

        public bool IsAdjacent(Vertex v, Vertex u)
        {
            throw new NotImplementedException();
        }
    }
}

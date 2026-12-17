using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3B_Graph_Datastructure
{
    /// <summary>
    /// Abstract Datatype representing operations
    /// to be perfomed by all type of Graphs
    /// </summary>
    internal interface iGraph
    {
        int Degree(Vertex v);
        
        bool IsAdjacent(Vertex v, Vertex u);

        List<Vertex> GetAdjacencies(Vertex v);
    }
}

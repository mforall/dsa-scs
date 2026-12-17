using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3B_Graph_Datastructure
{
    /// <summary>
    /// Represents an unweighted edge in a Graph
    /// </summary>
    internal class Edge
    {
        //Vertex on the left-hand side of the edge
        public Vertex v { get; private set; }

        //Vertex on the right-hand side of the edge
        public Vertex u { get; private set; }

        //Instanciates an edge object that connect Vertex v to Vertex u
        public Edge(Vertex v, Vertex u)
        {
            this.v = v;
            this.u = u;
        }

        public override string ToString()
        {
            return this.v.Label+this.u.Label;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3B_Graph_Datastructure
{
    /// <summary>
    /// Represents a Vertex (node) in a Graph Datastructure
    /// </summary>
    internal class Vertex
    {
        //Label used as unique identifier for the vertex
        public string Label { get; private set; }

        /// <summary>
        /// Overloaded constructor that instanciates a new vertex
        /// object with the given label
        /// </summary>
        /// <param name="label">string unique identifier for the vertex</param>
        public Vertex (string label)
        {
            this.Label = label;
        }

        /// <summary>
        /// Overrides the basic ToString() method to return the vertex label
        /// </summary>
        /// <returns>string  vertex label</returns>
        public override string ToString()
        {
            return this.Label;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace NModcom.Util
{

    /// <summary>
    /// ISimEnvReader is the interface of classes that read an XML-description of a 
    /// simulation and instantiate it.
    /// </summary>
    public interface ISimEnvReader
    {
        /// <summary>
        /// Creates a SimEnv and loads it according to the instructions in filename.
        /// </summary>
        /// <param name="filename">Name of the file describing the simulation.</param>
        /// <returns>A SimEnv.</returns>
        public ISimEnv LoadJson(string filename);

        /// <summary>
        /// Creates a SimEnv and loads it according to the instructions in the json argument.
        /// </summary>
        /// <param name="json">JSON string describing the simulation.</param>
        /// <returns>A SimEnv.</returns>
        public ISimEnv ReadJson(string json);
    }

}

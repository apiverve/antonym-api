using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.AntonymFinder
{
    /// <summary>
    /// Query options for the Antonym Finder API
    /// </summary>
    public class AntonymFinderQueryOptions
    {
        /// <summary>
        /// The word to get the antonyms for
        /// </summary>
        [JsonProperty("word")]
        public string Word { get; set; }

        /// <summary>
        /// Language of the antonyms, as an English name or ISO code (Spanish, es, es-MX). Defaults to English. Supported: English, Spanish, Catalan, Galician, Basque, Italian, Finnish, Croatian, Bulgarian, Icelandic, Albanian, Swedish, Greek, Indonesian, Malay, Chinese, Japanese, Polish, Thai, Danish, Hebrew, Norwegian Bokmål and Norwegian Nynorsk; any other value returns a 400.
        /// </summary>
        [JsonProperty("language")]
        public string Language { get; set; }
    }
}

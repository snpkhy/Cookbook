using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cookbook.Models;

namespace Cookbook.EventAggregator
{
    public class RecipeAddedEvent : PubSubEvent<Recipe>
	{
	}
}

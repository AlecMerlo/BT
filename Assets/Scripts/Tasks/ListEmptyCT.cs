using NodeCanvas.Framework;
using ParadoxNotion.Design;
using System.Collections.Generic;
using UnityEngine;


namespace NodeCanvas.Tasks.Conditions {

	public class ListEmptyCT : ConditionTask {
		public BBParameter<List<GameObject>> theList;

		protected override bool OnCheck() {
			return (theList.value.Count == 0);
		}
	}
}
using NodeCanvas.Framework;
using UnityEngine;
using ParadoxNotion.Design;
using System.Collections.Generic;


namespace NodeCanvas.Tasks.Actions {

	public class GetTopFilthAT : ActionTask {
		public BBParameter<GameObject> filthTarget;
		public BBParameter<List<GameObject>> filthObjs;

		protected override void OnExecute() {

            filthTarget.value = filthObjs.value[0];
			EndAction(true);
		}
	}
}
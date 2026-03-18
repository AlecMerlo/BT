using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;


namespace NodeCanvas.Tasks.Actions {

	public class SetRandomPosAT : ActionTask {
		public BBParameter<Transform> newPos;
		
		protected override void OnExecute() {
			newPos.value.position = new Vector3(Random.Range(-28, 28), 0, Random.Range(-28, 28));

			EndAction(true);
		}
	}
}
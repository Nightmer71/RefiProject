using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using Random = UnityEngine.Random;
using Unity.VisualScripting;

public class MyAgent : Agent
{
        // Public Variables
        public Rigidbody rBody;
        public Transform goalTransform;
        public Transform nootnoot;
        public float agentSpawnRange = 49.5f;
        public float goalSpawnRange = 9.5f;
        public float moveSpeed = 15f;
        private float previousDistanceToGoal;

        public override void OnEpisodeBegin()
        {
                // Reset movement
                rBody.velocity = Vector3.zero;
                rBody.angularVelocity = Vector3.zero;

                // Randomizing the starting position of Agent
                Vector3 randomStartPosition = GetRandomPosition(agentSpawnRange);
                transform.localPosition = randomStartPosition;

                // Randomizing the initial rotation
                transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

                // Randomizing the position of the Goal plane
                Vector3 randomGoalPosition;
                do
                {
                        randomGoalPosition = GetRandomPosition(goalSpawnRange);
                }
                while(Vector3.Distance(randomStartPosition, randomGoalPosition) < 5f);
                goalTransform.localPosition = randomGoalPosition;

                previousDistanceToGoal = Vector3.Distance(transform.localPosition, goalTransform.localPosition);
        }

        private Vector3 GetRandomPosition(float range)
        {
                float xPos = Random.Range(-range, range);
                float zPos = Random.Range(-range, range);
                return new Vector3(xPos, 0.5f, zPos);
        }

        public override void CollectObservations(VectorSensor sensor)
        {
                sensor.AddObservation(nootnoot.localPosition);
                // Mr. Nootnoot is wall hacking
                // sensor.AddObservation(goalTransform.localPosition);
                sensor.AddObservation(rBody.velocity);
        }

        public override void OnActionReceived(ActionBuffers actions)
        {
                var action = actions.DiscreteActions[0];
                Vector3 controlSignal = Vector3.zero;

                switch (action)
                {
                        case 1: controlSignal = transform.forward; break; // Forward
                        case 2: controlSignal = -transform.forward; break; // Backward
                        case 3: controlSignal = -transform.right; break; // Left
                        case 4: controlSignal = transform.right; break; // Right
                }

                rBody.AddForce(controlSignal * moveSpeed, ForceMode.VelocityChange);

                float currentDistanceToGoal = Vector3.Distance(transform.localPosition, goalTransform.localPosition);

                /*
                // mf should go closer with this
                if(currentDistanceToGoal < previousDistanceToGoal)
                {
                        AddReward(0.001f);
                }

                previousDistanceToGoal = currentDistanceToGoal;
                */

                // REWARD: Small penalty per step
                AddReward(-1f / MaxStep);
        }

        private void OnTriggerEnter(Collider other)
        {
                // Success condition
                if (other.CompareTag("Goal"))
                {
                        // 5 was too much
                        AddReward(2f);
                        EndEpisode();
                }
        }

        private void OnCollisionEnter(Collision collision)
        {
                if (collision.gameObject.CompareTag("Wall"))
                {
                        AddReward(-0.01f);
                }
        }

/*
        public override void Heuristic(in ActionBuffers actionsOut)
        {
                var actions = actionsOut.DiscreteActions;
                actions[0] = 0; // Default to 0 (No-op)

                // Map Keyboard Input to Discrete Actions:
                if (Input.GetKey(KeyCode.W))
                {
                        actions[0] = 1; // Forward
                }
                else if (Input.GetKey(KeyCode.S))
                {
                        actions[0] = 2; // Backward
                }
                else if (Input.GetKey(KeyCode.A))
                {
                        actions[0] = 3; // Left
                }
                else if (Input.GetKey(KeyCode.D))
                {
                        actions[0] = 4; // Right
                }
                
        }
*/
}

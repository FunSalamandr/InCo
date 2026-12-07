using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Simple Accelerometer to Gravity
/// Simple because:
/// - No smoothing, mapping or clamping of accelerometer data
/// - No 'Calibration': 'Normal' gravity is only with phone facing up on table. Cannot play in other orientations
/// - ...
/// </summary>
public class AccelerometerGravity : MonoBehaviour
{
    [SerializeField] float gravityStrength = 20f;

    void OnEnable()
    {
        // ToDo: Enable the 'current' Accelerometer
        
    }
    
    void OnDisable()
    {
        // ToDo: Disable the 'current' Accelerometer
        
    }
    
    void FixedUpdate()
    {
        if (Accelerometer.current == null) return;
        
        // ToDo: Read the value of the current accelerometer into a Vector3 variable
        
        
        // Map device's X/Y tilt to world's X/Z axes
        // gravity keeps pulling towards world's negative Y to not make the ball float
        // ToDo: create a Vector3 variable with the following mapping
        // new Vector's x = Accelerometer.x
        // new Vector's y = -1
        // new Vector's z = Accelerometer.z
        
        
        // ToDo: Set the new Vector3 to be the Physics gravity. Tweak strength etc.
        
    }
}
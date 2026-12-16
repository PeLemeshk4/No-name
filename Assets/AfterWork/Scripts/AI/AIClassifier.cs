<<<<<<< Updated upstream
using System;
using System.Collections.Generic;
using Unity.InferenceEngine;
using Unity.VisualScripting;
using UnityEngine;

public enum PlayerClass
{
    Stealther,
    Speedrunner,
    Warior
}

public class AIClassifier : IDisposable
=======
using Unity.InferenceEngine;
using UnityEngine;

public class AIClassifier
>>>>>>> Stashed changes
{
    private ModelAsset modelAsset;
    private Model runtimeModel;
    private Worker worker;

    public AIClassifier(ModelAsset modelAsset)
    {
        this.modelAsset = modelAsset;
        runtimeModel = ModelLoader.Load(modelAsset);
        worker = new Worker(runtimeModel, BackendType.GPUCompute);
    }

<<<<<<< Updated upstream
    public PlayerClass GetCLass(List<float> data)
    {
        float[] d = new float[data.Count];
        for (int i = 0; i < data.Count; i++)
        {
            if (i == 6)
            {
                d[i] = 8;
            }
            else
            {
                d[i] = data[i];
            }
        }
        /*
        d[0] = 81.59102f;
        d[1] = 0f;
        d[2] = 7f;
        d[3] = 1.45f;
        d[4] = 2.84f;
        d[5] = 38f;
        d[6] = 0.81f;
        d[7] = 0.77f;
        */
        using (Tensor<float> tensor = new Tensor<float>(new TensorShape(1, data.Count), d))
        {            
            worker.Schedule(tensor);

            using (Tensor<float> output = worker.PeekOutput().ReadbackAndClone() as Tensor<float>)
            {
                float maxValue = output[0, 0];
                int maxI = 0;
                Debug.Log(output[0, 0]);
                for (int i = 1; i < output.count; i++)
                {
                    Debug.Log(output[0, i]);
                    if (output[0, i] > maxValue)
                    {
                        maxI = i;
                        maxValue = output[0, i];
                    }
                }
                
                return (PlayerClass)maxI;
            }
        }
    }

    public void Dispose()
    {
        worker?.Dispose();
        worker = null;
=======
    public int GetClass()
    {
        Debug.Log(runtimeModel.inputs[0].shape);
        return -1;
>>>>>>> Stashed changes
    }
}

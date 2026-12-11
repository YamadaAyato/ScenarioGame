using System.Threading;
using UnityEngine;

public class Sample7 : MonoBehaviour
{
    private bool _isThreadFinished = false;

    private void Start()
    {

        for (int i = 0; i < 16; i++)
        {
            var thread = new Thread(() =>
            {
                while (!_isThreadFinished) // スレッドを継続するかのフラグ
                {
                    Debug.Log("Thread is running...");

                    //Thread.SpinWait(1000000); 

                    // SpinWait使わないで重い処理
                    for (int j = 0; j < 1000000; j++)
                    {
                        var temp = Mathf.Sqrt(j);
                    }
                }
                Debug.Log("Thread has finished.");
            });

            thread.Start();
        }
    }

    private void OnDestroy()
    {
        _isThreadFinished = true; // スレッドを終了させる
    }
}

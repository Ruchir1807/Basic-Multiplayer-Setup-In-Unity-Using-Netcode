using UnityEngine;
using UnityEngine.Rendering;
using Unity.Netcode;
using System.Runtime.CompilerServices;
using Unity.Collections;
using System.Collections.Generic;
public class PlayerNetwork : NetworkBehaviour
{
    [SerializeField] private Transform spawnedObjectPrefab;
    private Transform spawnedObjectTransform;
    private NetworkVariable<MyCustomData> randomNumber = new NetworkVariable<MyCustomData>(new MyCustomData {
        _int = 56,_bool = true,
    }, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    //randomNumber is the variable that can be used to synchronize across client and server
             //NetworkVariableWritePermission.Owner allows both client and server to rewrite the common variable 

    

    public struct MyCustomData: INetworkSerializable{
        public int _int;  //struct to define our own data type
        public bool _bool;
        public FixedString128Bytes _message; //cause string is a reference type and can contain non-fixed size data
        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref _int);
            serializer.SerializeValue(ref _bool);
            serializer.SerializeValue(ref _message);

        }
    } 

    
    public override void OnNetworkSpawn()
    {
        randomNumber.OnValueChanged += (MyCustomData previousValue, MyCustomData newValue) =>
        {
            Debug.Log(OwnerClientId + ";  " + newValue._int + "; " + newValue._bool+"; "+ newValue._message);

        };
    }
    
    void Update()
    {
       
        
        if (!IsOwner) { return; }//if not owner the doesnt allow to proceed stops the movement and then only the script attached gameobject can move
        Vector3 moveDir = new Vector3(0, 0, 0);

        if (Input.GetKeyDown(KeyCode.T)) {
            spawnedObjectTransform = Instantiate(spawnedObjectPrefab);
            spawnedObjectTransform.GetComponent<NetworkObject>().Spawn(true); //Instantiate + Spawn = correct networked creation, basically instantiate is local and spawn is for synchronizing all over NGO
            //object first exists locally by instantiating it and then NGO syncs it all over the network to other clients
           
            
            //TestServerRpc(new ServerRpcParams());
            
            //randomNumber.Value = new MyCustomData { _int = 100, _bool = false, _message = "Value changes here!"};
            
            a//TestClientRpc(new ClientRpcParams { Send = new ClientRpcSendParams { TargetClientIds = new List<ulong> { 1 } } } ); //targets clients with specific id's
        }

        if (Input.GetKeyDown(KeyCode.Y)) {
            spawnedObjectTransform.GetComponent<NetworkObject>().Despawn(true);
            Destroy(spawnedObjectTransform.gameObject);

        }

        if (Input.GetKey(KeyCode.W)) moveDir.z += 1f;
        if (Input.GetKey(KeyCode.S)) moveDir.z -= 1f;
        if (Input.GetKey(KeyCode.A)) moveDir.x -= 1f;
        if (Input.GetKey(KeyCode.D)) moveDir.x += 1f;
        
        float speed = 3f;
        transform.position += moveDir*speed*Time.deltaTime;

        
    }
    [ServerRpc]
        private void TestServerRpc(ServerRpcParams serverRpcParams)
        {
        Debug.Log("Testing the server rpc"+ OwnerClientId+"; "+serverRpcParams.Receive.SenderClientId); //prints on the server's console
    }

    [ClientRpc]
    private void TestClientRpc(ClientRpcParams clientRpcParams) {
        Debug.Log("TestClientRpc" + OwnerClientId); //prints on the client's console
    }
}

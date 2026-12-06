import socket
import threading
import json
import numpy as np
import cv2
import FindGrid
s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)

host = "127.0.0.1"
port = 5005

#Start and end coordinate for each boat. To differentiate boats that are next to eachother + their rotation
#[[[startX, startY], [endX, endY]],
# [[startX, startY], [endX, endY]],
# [[startX, startY], [endX, endY]]]
#Server runs until you manually stop it. Changes are only applied after restarting the script.
testData = [[[1,1],[1,3]],
            [[5,5],[5,6]],
            [[6,9],[9,9]]]

'''pData = [[[0,0],[0,4]],
        [[2,3],[2,6]],
        [[2,6],[5,6]]]

eData = [[[1,1],[1,3]],
        [[5,5],[5,6]],
        [[6,9],[9,9]]]'''

pData = [[0,0],[0,1],[0,2],[0,3],[0,4],
        [2,3],[2,4],[2,5],[2,6],
        [4,6],[5,6],[6,6]]

eData = [[1,1],[1,2],[1,3],
        [5,5],[5,6],
        [6,9],[7,9],[8,9],[9,9]]

s.bind((host, port))
print(host, port)
s.listen()

def acceptedClient(c, addr):
    print("Connected with: ", addr)
    boatTime = True
    history = np.zeros((10,10))
    while True:
        size = int(c.recv(64))
        c.send(bytes("Recieved", "utf-8"))
        print(size)
        raw = c.recv(size)
        if size > 40:
            nparr = np.frombuffer(raw, np.uint8)
            img = cv2.imdecode(nparr, cv2.IMREAD_COLOR)
            print(img)
            # cv2.imwrite("battleshipWebcam.jpg", img)
            # try:
            #     if boatTime:
            #         toSend = FindGrid.StartAnalysis().startAnalysis(cv2.imread("boatTest.jpg")) 
            #     else: 
            #         toSend = FindGrid.PlayAnalysis().newShot(img,history)
            #         history[toSend[0]][toSend[1]] = 1
            # except:
            #     pass
            toSend = [[[6, 0], [9, 0]], [[7, 1], [9, 1]], [[1, 2], [2, 2]], [[6, 3], [6, 5]], [[0, 9], [4, 9]]]
            print(np.array(toSend).tolist())
            c.send(bytes(json.dumps(np.array(toSend).astype(np.int8).tolist()), "utf-8"))
            '''
            raw = c.recv(120)
            data = eval(bytes.decode(raw))
            print(data)
            print(pData, eData)
            print(data == pData, data == eData)
            if (data == pData):
                c.send(bytes(json.dumps(eData), "utf-8"))
                print("sending: ", eData)
                break
            if (data == eData):
                c.send(bytes(json.dumps(pData), "utf-8"))
                print("sending: ", pData)
            '''
            break
        else:
            print(str(raw, "utf-8"))
            c.send(bytes(json.dumps(testData), "utf-8")) #(bytes("Hello! ^_^", "utf-8"))
            break
    c.close()

while True:
    print("started server")
    client, address = s.accept()
    print("found client")
    # args must be separate, if its written in the target it'll execute the function in main thread instead!
    thread = threading.Thread(target=acceptedClient, args=(client, address))
    thread.start()


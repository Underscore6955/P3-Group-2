import socket
import threading
import json
import numpy as np
import random
import cv2
import time
import FindGrid
s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)

#Lock thread if thread need to read/write a global variable

host = "127.0.0.1"
port = 5005
lock = threading.Lock()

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

gameID = []
gameData = {}

''.join(random.SystemRandom().choice('ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789') for _ in range(6))

s.bind((host, port))
print(host, port)
s.listen()

def acceptedClient(c, addr):
    global gameID, gameData
    print("Connected with: ", addr)
    history = np.zeros((10,10))
    while True:
        print("meow1", lock.__getstate__)
        code = str(c.recv(6), "utf-8")
        print(code)
        if code == '\x00':
            with lock:
                while code == '\x00' or code in gameID:
                    code = ''.join(random.SystemRandom().choice('ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789') for _ in range(6))
                gameID.append(code)
                c.send(bytes(code, "utf-8"))
                gameData[code] = {'Players': [c], 'Boats': {c: False, }, 'History': {c: False, }}
                #print(gameData, gameData.items())
                time.sleep(1)
        else:
            if c not in gameData[code]["Players"]:
                gameData[code]["Players"].append(c)
            boatTime = bool(int.from_bytes(c.recv(1)))
            #print(boatTime)
            size = int(c.recv(64))
            c.send(bytes("Recieved", "utf-8"))
            #print(size)
            raw = c.recv(size)
            if size > 40:
                nparr = np.frombuffer(raw, np.uint8)
                img = cv2.imdecode(nparr, cv2.IMREAD_COLOR)
                #print(img)
                cv2.imwrite("battleshipWebcam.jpg", img)
                try:
                    if boatTime:
                        toSend = [[[7, 1], [9, 1]], [[1, 2], [2, 2]], [[6, 3], [6, 5]], [[0, 9], [4, 9]]]
                        gameData[code]["Boats"][c] = toSend
                        #toSend = FindGrid.StartAnalysis().startAnalysis(cv2.imread("boatTest.jpg"))
                    else:
                        toSend = [2, 2]
                        #toSend = FindGrid.PlayAnalysis().newShot(cv2.imread("newShipButYellow.jpg"), history)
                        history[toSend[0]][toSend[1]] = 1
                        gameData[code]["History"][c] = history
                except:
                    #c.close()
                    pass
                print(gameData.items())
                print(type(gameData[code]["Boats"]))
                #print(np.array(toSend).tolist())
                c.send(bytes(json.dumps(np.array(toSend).astype(np.int8).tolist()), "utf-8"))
                #break
            else:
                print(str(raw, "utf-8"))
                c.send(bytes(json.dumps(testData), "utf-8")) #(bytes("Hello! ^_^", "utf-8"))
                #break
    #c.close()
    print("Done!")

if __name__ == "__main__":
    while True:
        print("started server")
        client, address = s.accept()
        #args must be separate, if its written in the target it'll execute the function in main thread instead!
        thread = threading.Thread(target=acceptedClient, args=(client, address))
        thread.start()


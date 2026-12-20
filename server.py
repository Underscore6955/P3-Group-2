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

host = "192.168.0.190" #Replace IP
port = 50005
lock = threading.Lock()

#Start and end coordinate for each boat. To differentiate boats that are next to eachother + their rotation
#[[[startX, startY], [endX, endY]],
# [[startX, startY], [endX, endY]],
# [[startX, startY], [endX, endY]]]
#Server runs until you manually stop it. Changes are only applied after restarting the script.
testData = [[[1,1],[1,3]],
            [[5,5],[5,6]],
            [[6,9],[9,9]]]

tShots = [[1, 1], [2, 2], [0, 1], [2, 1], [1, 2], [2, 3], [1, 3], [1, 2], [0, 0], [6, 0], [5, 5], [7, 0], [5, 6], [8, 0], [6, 9], [9, 0], [7, 9], [7, 1], [8, 9], [8, 1], [9, 9], [9, 1], [0, 3], [6, 3], [0, 4], [6, 4], [0, 5], [6, 5], [0, 6], [0, 9], [0, 7], [1, 9], [2, 0], [2, 9], [3, 0], [3, 9], [4, 0], [4, 9]]
#[[[6, 0], [9, 0]], [[7, 1], [9, 1]], [[1, 2], [2, 2]], [[6, 3], [6, 5]], [[0, 9], [4, 9]]]
#[[[1,1],[1,3]], [[5,5],[5,6]], [[6,9],[9,9]], [[0, 3], [0, 7]], [[2, 0],[4, 0]]]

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

#''.join(random.SystemRandom().choice('ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789') for _ in range(6))

s.bind((host, port))
print(host, port)
s.listen()

def acceptedClient(c, addr):
    global gameID, gameData, tShots
    print("Connected with: ", addr, time.ctime())
    history = np.zeros((10,10))
    playerIndex = 0
    enemy = None
    gameCode = []
    while True:
        try:
            code = str(c.recv(6), "utf-8")
            #print(code, addr, time.ctime())
            if code == '\x00':
                with lock:
                    while code == '\x00' or code in gameID:
                        code = ''.join(random.SystemRandom().choice('ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789') for _ in range(6))
                    gameID.append(code)
                    gameCode.append(code)
                    print(gameCode)
                    c.send(bytes(code, "utf-8"))
                    gameData[code] = {'Players': [c], 'Boats': {c: [], }, 'History': {c: history, }}
                    #print(gameData, gameData.items())
                    time.sleep(1)
            else:
                if c not in gameData[code]["Players"]:
                    gameCode.append(code)
                    print(gameCode)
                    gameData[code]["Players"].append(c)
                    playerIndex = 1

                #print("Get boat time", addr, time.ctime())
                boatTime = bool(int.from_bytes(c.recv(1)))
                #print(boatTime)
                #print("Get size", addr, time.ctime())
                size = int(c.recv(64))
                #print(size)
                #print("Send recieved", addr, time.ctime())
                c.send(bytes("Recieved", "utf-8"))
                #print(size)
                #print("Get raw", addr, time.ctime())
                raw = c.recv(size)
                while len(raw) < size:
                    #print(len(raw), #print(type(raw)))
                    raw += c.recv(size-len(raw))
                #print(size, len(raw))
                try:
                    #print("image", addr, time.ctime())
                    nparr = np.frombuffer(raw, np.uint8)
                    img = cv2.imdecode(nparr, cv2.IMREAD_COLOR)
                    #print(img, "\n", addr, time.ctime(), "\n", img.shape)
                    if img is None:
                        print("No image", "\nSize",  size, "\nRaw data", raw, "\nNumpy image", img, "\n", addr, time.ctime())
                        c.send(bytes(1))
                        continue

                    if boatTime:
                        print("boat time", addr, time.ctime())
                        #toSend = [[[6, 0], [9, 0]], [[7, 1], [9, 1]], [[1, 2], [2, 2]], [[6, 3], [6, 5]], [[0, 9], [4, 9]]]
                        #if toSend in gameData[code]["Boats"].values():
                        #    toSend = [[[1,1],[1,3]], [[5,5],[5,6]], [[6,9],[9,9]], [[0, 3], [0, 7]], [[2, 0],[4, 0]]]
                        toSend = FindGrid.StartAnalysis().startAnalysis(img)
                        print("finished anal")
                        gameData[code]["Boats"][c] = toSend[0]
                        print("set data")
                    else:
                        print("Shot", addr, time.ctime())
                        with lock: toSend = tShots.pop(0)
                        #toSend = FindGrid.PlayAnalysis().newShot(img, history)
                        #history[toSend[0]][toSend[1]] = 1
                        gameData[code]["History"][c] = history[toSend[0]][toSend[1]] = 1
                except KeyboardInterrupt:
                    print("keyboard interrupt", addr, time.ctime())
                    exit()
                except:
                    #print(str(raw, "utf-8"))
                    print("exception boat", addr, time.ctime())
                    c.send(bytes(1))
                    #c.send(bytes(json.dumps(testData), "utf-8")) #(bytes("Hello! ^_^", "utf-8"))
                    #c.close()
                    continue
                #print(gameData.items())
                #print(playerIndex, addr)
                #print(type(gameData[code]["Boats"]))
                #print(np.array(toSend).tolist())
                print("Send toSend", toSend, "\n", addr, time.ctime())
                c.send(bytes(json.dumps(np.array(toSend).astype(np.int8).tolist()), "utf-8"))
                #break

                c.recv(1)

                if enemy is None and len(gameData[code]["Players"]) == 2:
                    print("find enemy", addr, time.ctime())
                    enemy = gameData[code]["Players"][(1+playerIndex)%2]
                    if playerIndex == 1:
                        print("Get enemy boats", addr, time.ctime())
                        c.send(bytes(json.dumps(gameData[code]["Boats"][enemy]), "utf-8"))
                if enemy is not None:
                    print("send to enemy:", toSend, "\n", addr, time.ctime())
                    enemy.send(bytes(json.dumps(np.array(toSend).astype(np.int8).tolist()), "utf-8"))
        except KeyboardInterrupt:
            #print("keyboard interrupt", addr, time.ctime())
            exit()
        except:
            #print("Exception while true", addr, time.ctime())
            break
            #print(gameData)
            #print(gameID)
        #tShots = [[1, 1], [2, 2], [0, 1], [2, 1], [1, 2], [2, 3], [1, 3], [1, 2], [0, 0], [6, 0], [5, 5], [7, 0], [5, 6], [8, 0], [6, 9], [9, 0], [7, 9], [7, 1], [8, 9], [8, 1], [9, 9], [9, 1], [0, 3], [6, 3], [0, 4], [6, 4], [0, 5], [6, 5], [0, 6], [0, 9], [0, 7], [1, 9], [2, 0], [2, 9], [3, 0], [3, 9], [4, 0], [4, 9]]

    with lock:
        if gameCode[0] in gameID or gameCode[0] in gameData:
            gameData[gameCode[0]]["Players"][(1+playerIndex)%2].close()
            gameData.pop(gameCode[0])
            gameID.remove(gameCode[0])
            gameCode.remove(gameCode[0])
            print(gameData, gameID, gameCode)
    c.close()
    print("Done!")

def matchingPlayers(c, addr):
    while True:
        code = str(c.recv(6), "utf-8")
        #print(code)
        with lock:
            if code in gameID and len(gameData[code]["Players"]) < 2:
                #print("game exist")
                c.send(int.to_bytes(1))
            else:
                #print("game doesn't exist or is full")
                c.send(int.to_bytes(0))
        return

if __name__ == "__main__":
    while True:
        client, address = s.accept()
        with lock:
            check = bool(int.from_bytes(client.recv(1)))
            if check:
                thread = threading.Thread(target=matchingPlayers, args=(client, address))
            else:
                thread = threading.Thread(target=acceptedClient, args=(client, address))
            time.sleep(1)
        #args must be separate, if its written in the target it'll execute the function in main thread instead!
        thread.start()


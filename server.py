import socket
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

s.bind((host, port))
print(host, port)
s.listen(1)

while True:
    c, addr = s.accept()
    print("Connected with: ", addr)
    size = int(c.recv(64))
    raw = c.recv(size)

    if size > 40:
        nparr = np.frombuffer(raw, np.uint8)
        img = cv2.imdecode(nparr, cv2.IMREAD_COLOR)
        cv2.imwrite("battleshipWebcam.jpg", img)
        FindGrid.input = img
        try:
            FindGrid.GridAnalysis().startAnalysis(img, 3)
        except:
            print("Could not detect points.")
        cv2.imshow("meow", img)
        cv2.destroyAllWindows()
        testData = [[[3,1],[3,3]],
                    [[4,5],[4,6]],
                    [[6,2],[9,2]]]
    else:
        print(str(raw, "utf-8"))

    c.send(bytes(json.dumps(testData), "utf-8")) #(bytes("Hello! ^_^", "utf-8"))
    c.close()

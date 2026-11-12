import socket
import json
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
    print(str(c.recv(1024), "utf-8"))
    c.send(bytes(json.dumps(testData), "utf-8")) #(bytes("Hello! ^_^", "utf-8"))
    c.close()
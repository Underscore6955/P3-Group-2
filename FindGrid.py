import cv2
import numpy
import math
import shapely
import glob
num = 0
class ImageAdjusting:
    def fastThreshold(self, image, thresholdRange):
        thresholdRange = self.hsvToCVHsv(thresholdRange)
        image = cv2.cvtColor(image.copy(), cv2.COLOR_BGR2HSV)
        finalImage = numpy.zeros((image.shape[0], image.shape[1])).astype(numpy.uint8)
        for i in range(len(thresholdRange)):
            print(finalImage.shape)
            print(cv2.inRange(image,(thresholdRange[i][0],thresholdRange[i][2],thresholdRange[i][4]),(thresholdRange[i][1],thresholdRange[i][3],thresholdRange[i][5])).shape)
            finalImage = cv2.add(finalImage,cv2.inRange(image,(thresholdRange[i][0],thresholdRange[i][2],thresholdRange[i][4]),(thresholdRange[i][1],thresholdRange[i][3],thresholdRange[i][5])))
        global num
        num+=1
        cv2.imwrite(f'test{num}.jpg', finalImage)
        return finalImage
    def threshold(self, image, thresholdRange):
        print("Applying threshold...")
        thresholdRange = self.hsvToCVHsv(thresholdRange)
        image = cv2.cvtColor(image, cv2.COLOR_BGR2HSV)
        totalLines = len(image) - 1
        for y, row in enumerate(image):
            for x, pixel in enumerate(row):
                image[y][x] = self.pixelColor(pixel, thresholdRange)
            print(f"\rFinished line {y} of {totalLines}", end="", flush=True)
        print()
        print("Finished threshold")
        return cv2.cvtColor(image,cv2.COLOR_HSV2BGR)
    def pixelColor(self, pixel, colorRange):
            return [0,0,255] if self.inColorRange(pixel, colorRange) else [0,0,0]
    def inColorRange(self, color, colorRange):
        for i in colorRange:
            if (i[0] < color[0] < i[1] and i[2] < color[1] < i[3] and i[4] < color[2] < i[5]):
                return True
        return False
    def hsvToCVHsv(self, colorRange):
            for outer, i in enumerate(colorRange):
                for inner, parameter in enumerate(i):
                    if inner <= 1:
                        colorRange[outer][inner] = parameter * 0.70833
            return colorRange
    def convolute(self, image, diameter):
        #return cv2.filter2D(image.astype(numpy.float32), cv2.CV_32F, numpy.ones((diameter,diameter)))
        return cv2.threshold(cv2.filter2D(image.astype(numpy.float32), cv2.CV_32F, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(diameter,diameter))).astype(numpy.uint8), 0, 255, cv2.THRESH_BINARY)[1]

class BlobAnalysis:
    def opening(self, image, diameter):
        print("Applying opening...")
        image = cv2.dilate(image, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(diameter,diameter)))
        image = cv2.erode(image, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(diameter,diameter)))
        image = ImageAdjusting().convolute(image,30).astype(numpy.uint8)
        image = cv2.dilate(image, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(20,20)))
        image = cv2.erode(image, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(60,60)))
        print("Opening finished")
        return image
    def findBlobs(self, image):
        analysis = cv2.connectedComponentsWithStats(image,4,cv2.CV_32S)
        return analysis
class GridPoints:
    def findGridPoints(self, grid):
        print("Finding grid points...")
        (totalLabels, label_ids, values, centroid) = grid
        totalDiffMax = []
        totalDiffMin = []
        closest = []
        diffX = [0,0]
        diffY = [0,0]
        points = []
        print("Eliminating unfit points...")
        for cur in range(0,totalLabels):
            area = values[cur, cv2.CC_STAT_AREA]
            if 100 > area or area > 30000:
                totalLabels-= 1
                continue
            curPoint = (int(centroid[cur][0]), int(centroid[cur][1]))
            closest.append([(0,0),(9999,9999),(9999,9999),(9999,9999),(9999,9999)])
            points.append(curPoint)
        totalPoints = len(points) - 1
        print("Sorting point difference vectors...")
        for cur in range(0, len(points)):
            print(f"\rFinding closest for point {cur} of {totalPoints}", end="", flush=True)
            curPoint = points[cur]
            closest[cur][0] = curPoint
            for find in range(0, totalLabels):
                if (find) == cur:
                    continue
                curDist = ((int(points[find][0]) - curPoint[0]), (int(points[find][1])- curPoint[1]))
                temp = curDist
                for i in range(1,len(closest[cur])):
                    if (sum(abs(x) for x in temp)) < sum(abs(x) for x in closest[cur][i]):
                        temp2 = temp
                        temp = closest[cur][i]
                        closest[cur][i] = temp2
            x = [0,0,0,0]
            y = [0,0,0,0]
            for i in range(1,len(closest[cur])):
                x[i-1] = closest[cur][i][0]
                y[i-1] = closest[cur][i][1]
                if abs(x[i-1]) > abs(y[i-1]):
                    diffY[self.findSign(x[i-1], y[i-1])] += 1
                else:
                    diffX[self.findSign(x[i-1], y[i-1])] += 1
            x.sort(key=abs)
            y.sort(key=abs)
            totalDiffMax.extend([(x[2],y[2]),(x[3],y[3])])
            totalDiffMin.extend([(x[0],y[0]),(x[1],y[1])])
        xSign = 0 if diffX[0] - 30 < diffX[1] < diffX[0] + 30 else diffX.index(max(diffX)) * -2 + 1
        ySign = 0 if diffY[0] - 30 < diffY[1] < diffY[0] + 30 else diffY.index(max(diffY)) * -2 + 1
        print()
        return closest, totalDiffMax, totalDiffMin, totalLabels, xSign, ySign
    def findSign(self, num1, num2):
        return 0 if numpy.sign(num1) == numpy.sign(num2) else 1

class GridAnalysis:
    def startAnalysis(self, input, num):
        print("Starting analysis...")
        output = input
        cv2.imwrite("test.jpg",input)
        input = cv2.blur(input,(5,5))
        print("1")
        ImageAdjusting().fastThreshold(input, [[110,140,80,155,90,220]])
        print("2")
        ImageAdjusting().fastThreshold(input, [[110,140,60,155,140,220]])
        print("3")
        ImageAdjusting().fastThreshold(input, [[90,140,60,155,140,220]])
        print("4")
        ImageAdjusting().fastThreshold(input, [[110,140,60,155,140,250]])
        print("5")
        ImageAdjusting().fastThreshold(input, [[110,140,60,200,140,220]])
        print("6")
        ImageAdjusting().fastThreshold(input, [[115,140,80,155,85,220]])
        print("7")
        input = ImageAdjusting().fastThreshold(input, [[110,130,90,155,85,220]])
        input = ImageAdjusting().convolute(input, 9)
        input = BlobAnalysis().opening(input, 30)
        points = 0
        iters = 0
        while points < 90 and iters < 10:
            if iters > 0:
                input = cv2.erode(input, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(5+iters,5+iters)))
                input = cv2.dilate(input, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(4+iters,4+iters)))
            #UI really *really* doesn't like not being in main thread, it makes the program hang.
            #The server will never call this from a main thread, so I made it only run if this script is ran directly.
            #cv2.imwrite("test.jpg", input)
            (grid, downVector, rightVector) = self.analyseImage(input)
            if grid is None:
                return (None, None)
            points = len(grid)
            iters+=1
        if __name__ == '__main__':
            cv2.imshow(f'output {num} iteration {iters}',cv2.resize(input, None, fx=0.2,fy=0.2))
        output = self.drawLines(output, grid, downVector, rightVector)
        corner = self.findCorner(grid,downVector,rightVector)
        if corner == None:
            return (None, None)
        grid = self.calcRemains(grid,corner,downVector,rightVector)
        output = self.putDots(grid,output)
        output = self.writeNames(grid, output)
        print("Showing results")
        if __name__ == '__main__':
            cv2.imshow(f'Output {num}',cv2.resize(output, None, fx=0.25,fy=0.25))
        print("Finished")
        return (grid, output)
    def analyseImage(self, image):
        analysis = BlobAnalysis().findBlobs(image)
        rawGrid = GridPoints().findGridPoints(analysis)
        (grid, downVector, rightVector) = self.findDist(rawGrid)
        if grid is None:
            return (None, None, None)
        grid = self.eliminateOutsideGrid(grid, downVector, rightVector, image.copy())
        return (grid, downVector, rightVector)
    def findDist(self, rawGrid):
        (closest, totalDiffMax, totalDiffMin, totalLabels, diffX, diffY) = rawGrid
        try:
            maxX, maxY = zip(*totalDiffMax)
            minX, minY = zip(*totalDiffMin)
        except:
            return (None, None, None)
        values = (maxX, maxY, minX, minY)
        averageDiff = [0,0,0,0]
        print("Finding vectors between points...")
        for i in range(0,len(values)):
            sortedList = list(values[i])
            sortedList.sort(key=abs)
            median = sortedList[int(len(sortedList)/2)]
            medianRange = (abs(median)-25,abs(median)+25)
            temp = 0
            for curValue in range(0,len(sortedList)):
                if (medianRange[0] < abs(sortedList[curValue]) < medianRange[1]):
                    temp += 1
                    averageDiff[i] += abs(sortedList[curValue])
            averageDiff[i] /= temp
        downVector = (averageDiff[2]*diffX, averageDiff[1])
        rightVector = (averageDiff[0], averageDiff[3]*diffY)
        print(f'Vectors found, down vector is {downVector}, right vector is {rightVector}')
        return closest, downVector, rightVector
    def drawLines(self, image, grid, downVector, rightVector):
        print("Drawing lines between points...")
        allowance = 25
        for i in range(0,len(grid)):
            for j in range(1,len(grid[i])):
                #cv2.line(image,grid[i][0], (grid[i][0][0] + grid[i][j][0], grid[i][0][1] + grid[i][j][1]),(0,255,255),4)
                #cv2.circle(image,grid[i][0],2,(0,0,255),4)
                if (self.comparePoints(downVector, grid[i][j], allowance) or self.comparePoints(rightVector, grid[i][j], allowance)):
                    #cv2.circle(image,grid[i][0],25,(0,255,255),7)
                    cv2.line(image, grid[i][0], (grid[i][0][0] + grid[i][j][0], grid[i][0][1] + grid[i][j][1]), (0,255,0), 3)
        return image
    def findCorner(self, grid, downVector, rightVector):
        print("Finding top left corner...")
        curMin = None
        for point in range(0, len(grid)):
            if curMin == None or None in grid[curMin]:
                curMin = point
                continue
            else:
                curMin = point if grid[point][0][0] + grid[point][0][1] < grid[curMin][0][0] + grid[curMin][0][1] else curMin
        try:
            return (grid[curMin][0][0]- 20,grid[curMin][0][1])
        except:
            return None
    def eliminateOutsideGrid(self,grid, downVector, rightVector, image):
        outputGrid = []
        image = cv2.threshold(image, 0, 255, cv2.THRESH_BINARY)[1]
        image = cv2.cvtColor(image,cv2.COLOR_GRAY2BGR)
        print("Eliminating points outside of grid...")
        for i in range(0,len(grid)):
            pointsConnected = self.connectedPoints(grid, i, downVector, rightVector, image)
            cv2.putText(image,str(pointsConnected), grid[i][0],cv2.FONT_HERSHEY_COMPLEX,2,(0,255,0),2)
            if (pointsConnected >= 10):
                outputGrid.append(grid[i])
            print(f"\rPoint {i} of {len(grid)} is connected to {pointsConnected} points", end="", flush=True)
        print()
        cv2.imwrite(f'{file.replace('imgs', 'Results').replace('.jpg','')}_Connected.jpg', image)
        return outputGrid
    def connectedPoints(self, grid, i, downVector, rightVector, image):
        total = 0
        dir = (downVector, (-downVector[0], -downVector[1]), rightVector, (-rightVector[0], -rightVector[1]))
        for j in range(4):
            prevPoint = grid[i][0]
            buffer = 0
            for k in range(0, 9):
                if buffer > 3:
                    break
                closest = None
                accepted = []
                # if i == 60:
                #     cv2.line(image,(int(grid[i][0][0]),int(grid[i][0][1])),(int(prevPoint[0]),int(prevPoint[1])),(0,0,255),20)
                for l in range(0, len(grid)):
                    comparePoint = self.isConnected(j, grid[l][0], prevPoint, dir)
                    if comparePoint[1] is True:
                        accepted.append(comparePoint[0])
                if len(accepted) > 0:
                    for point in accepted:
                        closest = point if closest is None or math.dist((prevPoint[0] + dir[j][0],prevPoint[1] + dir[j][1]), point) < math.dist((prevPoint[0] + dir[j][0],prevPoint[1] + dir[j][1]), closest) else closest
                    prevPoint = closest
                    total += 1
                    continue
                else:
                    buffer += 1
                    prevPoint = (prevPoint[0] + dir[j][0],prevPoint[1] + dir[j][1])
        return (total)
    def isConnected(self, j, comparePoint, findPoint, dir):
        if self.comparePoints((findPoint[0] + dir[j][0],findPoint[1] + dir[j][1]),comparePoint,40):
            return (comparePoint, True)
        return ((findPoint[0] + dir[j][0],findPoint[1] + dir[j][1]), False)
    def calcRemains(self, grid, a1,downVector, rightVector):
        newGrid = []
        for i in range(10):
            newGrid.append([])
            for j in range(10):
                newGrid[i].append(None)
        newGrid[0][0] = a1
        comparePoint = None
        for i in range(10):
            for j in range(10):
                if newGrid[i][j] != None:
                    continue
                if j == 0:
                    comparePoint = (newGrid[i-1][j][0] + rightVector[0], newGrid[i-1][j][1] + rightVector[1])
                else:
                    comparePoint = (newGrid[i][j-1][0] + downVector[0], newGrid[i][j-1][1] + downVector[1])
                accepted = []
                for point in grid:
                    if self.comparePoints((point[0][0], point[0][1]), comparePoint,60):
                        accepted.append((point[0][0], point[0][1]))
                    if len(accepted) > 0:
                        closest = None
                        for point in accepted:
                            closest = point if closest is None or math.dist((comparePoint[0] + dir[j][0],comparePoint[1] + dir[j][1]), point) < math.dist((comparePoint[0] + dir[j][0],comparePoint[1] + dir[j][1]), closest) else closest
                        newGrid[i][j] = (closest[0], closest[1])
                        break
                if newGrid[i][j] == None:
                    newGrid[i][j] = comparePoint
        return newGrid
    def writeNames(self, grid, image):
        print("Writing coordinates...")
        for i in range(0, len(grid)):
            for j in range(0, len(grid[i])):
                cv2.putText(image, self.coordConv((i,j)), (int(grid[i][j][0]-15), int(grid[i][j][1])), cv2.FONT_HERSHEY_COMPLEX, 2,(0,255,255),2)
        return image
    def coordConv(self, coord):
        return (chr(coord[1] + 97) + str(coord[0] + 1)).upper()
    def putDots(self, grid, image):
        for line in grid:
            for point in line:
                cv2.circle(image,(int(point[0]), int(point[1])),5,(0,0,255),5)
        return image
    def comparePoints(self, origin, comparePoint, allowance):
        return comparePoint[0] - allowance < origin[0] < comparePoint[0] + allowance and comparePoint[1] - allowance < origin[1] < comparePoint[1] + allowance

class PlayAnalysis:
    def newShot(self, img, history):
        img = self.findShots(img)
        diff = numpy.ravel(numpy.subtract(img, history))
        one = numpy.where(diff == 1)[0]
        if len(one) != 1:
            return False
        return numpy.array((one[0] / 10, one[0] % 10)).astype(numpy.int8)
    def findShots(self, img):
        grid = GridAnalysis().startAnalysis(img.copy(), 0)[0]
        if grid[0] == None:
            return None
        img = cv2.dilate(ImageAdjusting().fastThreshold(img,[[20,40,230,255,200,250]]),cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(20,20)))
        points = []
        analysis = BlobAnalysis().findBlobs(img)
        for i in range(len(analysis[3])):
            point = analysis[3][i]
            if shapely.contains(shapely.Polygon([grid[0][0],grid[0][9],grid[9][9],grid[9][0]]),shapely.Point(point)) and 100 < analysis[2][i, cv2.CC_STAT_AREA] < 100000:
                points.append(point)
                cv2.circle(img,(int(point[0]),int(point[1])),10,(0,0,255),10)
        closest = (0,0)
        toReturn = numpy.zeros((10,10)).astype(numpy.int8)
        for point in points:
            for i in range(10):
                for j in range(10):
                    closest = (i,j) if math.dist(grid[i][j],point) < math.dist(grid[closest[0]][closest[1]],point) else closest
            toReturn[closest[0]][closest[1]] = 1
        return toReturn
class StartAnalysis:
    def findBoats(self, img):
        grid = GridAnalysis().startAnalysis(img.copy(), 0)[0]
        if grid[0] == None:
            return None
        img = ImageAdjusting().fastThreshold(img,[[180,255,12,40,170,250],[0,30,12,40,170,250]])
        img = cv2.dilate(img,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(5,5)))
        (totalLabels, label_ids, values, centroid) = BlobAnalysis().findBlobs(img)
        polygon = shapely.affinity.scale(shapely.Polygon([grid[0][0],grid[0][9],grid[9][9],grid[9][0]]),xfact=1.1,yfact=1.1)
        boats = []
        for i in range(len(centroid)):
            if 100 < values[i, cv2.CC_STAT_AREA] < 50000:
                if shapely.contains(polygon,shapely.Point(centroid[i])):
                    x = values[i, cv2.CC_STAT_LEFT]
                    y = values[i, cv2.CC_STAT_TOP]
                    w = values[i, cv2.CC_STAT_WIDTH]
                    h = values[i, cv2.CC_STAT_HEIGHT]
                    component_mask = (label_ids[y:y+h, x:x+w] == i).astype(numpy.uint8)
                    edges = max(cv2.findContours(component_mask, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)[0], key=cv2.contourArea)
                    corners = cv2.boxPoints(cv2.minAreaRect(edges)) + numpy.array([x, y], dtype=numpy.float32)
                    boats.append((corners))
        return (boats, grid)
    def boatCoords(self, boat, grid):
        maxCoord = None
        minCoord = None
        for i in range(10):
            for j in range(10):
                if shapely.contains(shapely.Polygon([boat[0],boat[1],boat[2],boat[3]]),shapely.Point(grid[i][j])):
                    maxCoord = [i, j] if maxCoord == None or numpy.sum(maxCoord) < i + j else maxCoord
                    minCoord = [i, j] if minCoord == None or numpy.sum(minCoord) > i + j else minCoord
        print(f'{GridAnalysis().coordConv(minCoord)}, {GridAnalysis().coordConv(maxCoord)}')
        return [minCoord, maxCoord]
        return f'{GridAnalysis().coordConv(minCoord)}, {GridAnalysis().coordConv(maxCoord)}'
    def startAnalysis(self, img):
        (boats, grid) = StartAnalysis().findBoats(img)
        newBoats = []
        for boat in boats:
            newBoats.append(StartAnalysis().boatCoords(boat, grid))
        return newBoats
if __name__ == '__main__':
    # GridAnalysis().startAnalysis(cv2.imread("./Test/Images/Background/grey.jpg"), 0)
    # cv2.waitKey(0)
    # img = cv2.imread("./Test/Images/Distance/very_close.jpg")
    # cv2.imshow("imgnocolor", cv2.resize(ImageAdjusting().fastThreshold(img,[[110,140,70,155,110,220]]), None, fx=0.2,fy=0.2))
    # anal = GridAnalysis().startAnalysis(img,0)
    # if anal[1] is not None:
    #     cv2.imshow("imgcolor", cv2.resize(anal[1], None, fx=0.2,fy=0.2))
    # cv2.waitKey(0)
    # exit()
    print("hi")
    for file in glob.glob(f'./TestNew/imgs/*'):
        #for file in glob.glob(f'{folder}/*'):
            img = GridAnalysis().startAnalysis(cv2.imread(file), 0)[1]
            if img is None:
                img = cv2.imread(file)
            cv2.imwrite(f'{file.replace('imgs', 'Results').replace('.jpg','')}_Result.jpg', img)
# exit()
# #Makes the code below run only if the script was run directly, and not called by another script.
# #Apparently importing the script to server.py calls it, this it to prevent it from running when the server starts.
# if __name__ == '__main__':
#     history = None
#     for i in range(len(shots)):
#         # if(i == 2):
#         #     continue
#         if GridAnalysis().startAnalysis(shots[i], i)[0] == None:
#             print("failed")
#     cv2.waitKey(0)

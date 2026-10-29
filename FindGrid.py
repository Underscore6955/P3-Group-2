from email.mime import image

import cv2
import numpy 
import math

input = [cv2.imread("battleShip.jpg"),cv2.imread("battleShip2.jpg"),cv2.imread("newShip.jpg"),cv2.imread("newShip2.jpg"),]

def showFitted(name, image):
    height, width = image.shape[:2]
    scale = min(1100 / width, 900 / height, 1)
    display_size = (round(width * scale), round(height * scale))
    display_image = cv2.resize(image, display_size) if scale < 1 else image
    cv2.namedWindow(name, cv2.WINDOW_NORMAL)
    cv2.imshow(name, display_image)
    cv2.resizeWindow(name, *display_size)

class ImageAdjusting:
    def fastThreshold(self, image, thresholdRange):
        thresholdRange = self.hsvToCVHsv(thresholdRange)
        image = cv2.cvtColor(image, cv2.COLOR_BGR2HSV)
        finalImage = numpy.zeros((image.shape[0], image.shape[1])).astype(numpy.uint8)
        for i in range(len(thresholdRange)):
            print(finalImage.shape)
            print(cv2.inRange(image,(thresholdRange[i][0],thresholdRange[i][2],thresholdRange[i][4]),(thresholdRange[i][1],thresholdRange[i][3],thresholdRange[i][5])).shape)
            finalImage = cv2.add(finalImage,cv2.inRange(image,(thresholdRange[i][0],thresholdRange[i][2],thresholdRange[i][4]),(thresholdRange[i][1],thresholdRange[i][3],thresholdRange[i][5])))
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
        return cv2.threshold(image, 0, 255, cv2.THRESH_BINARY)[1]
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
        input = cv2.blur(input,(5,5))
        input = ImageAdjusting().fastThreshold(input, [[121,130,80,135,150,200]])
        input = ImageAdjusting().convolute(input, 9)
        input = BlobAnalysis().opening(input, 30)
        points = 0
        iters = 0
        while points < 85 and iters < 8:
            if iters > 0:
                input = cv2.erode(input, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(40+iters*2,40+iters*2)))
                input = cv2.dilate(input, cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(39+iters*2,39+iters*2)))
            showFitted(f'output {num} iteration {iters}', input)
            (grid, downVector, rightVector) = self.analyseImage(input)
            points = len(grid)
            iters+=1
        showFitted(f'output {num}', input)
        output = self.drawLines(output, grid, downVector, rightVector)
        grid = self.calcRemains(grid,self.findCorner(grid,downVector,rightVector),downVector,rightVector)
        output = self.putDots(grid,output)
        output = self.writeNames(grid, output)
        print("Showing results")
        showFitted(f'Output {num}', output)
        print("Finished")
    def findGridCenters(self, image):
        gray = cv2.cvtColor(image, cv2.COLOR_BGR2GRAY)
        gray = cv2.medianBlur(gray, 5)
        circles = cv2.HoughCircles(
            gray,
            cv2.HOUGH_GRADIENT,
            dp=1.2,
            minDist=90,
            param1=100,
            param2=40,
            minRadius=12,
            maxRadius=40,
        )
        if circles is None:
            return []

        height, width = image.shape[:2]
        board_circles = circles[0]
        board_circles = board_circles[
            (board_circles[:, 1] > height * 0.22)
            & (board_circles[:, 0] > width * 0.16)
            & (board_circles[:, 0] < width * 0.90)
        ]
        if len(board_circles) < 50:
            return []

        criteria = (
            cv2.TERM_CRITERIA_EPS + cv2.TERM_CRITERIA_MAX_ITER,
            100,
            0.1,
        )
        axis_centers = []
        for axis in (0, 1):
            values = board_circles[:, axis].astype(numpy.float32).reshape(-1, 1)
            _, _, centers = cv2.kmeans(
                values,
                10,
                None,
                criteria,
                10,
                cv2.KMEANS_PP_CENTERS,
            )
            axis_centers.append(numpy.sort(centers.ravel()))

        column_centers, row_centers = axis_centers
        return [
            [
                (int(round(column_centers[column])), int(round(row_centers[row])))
                for column in range(10)
            ]
            for row in range(10)
        ]
    def analyseImage(self, image):
        analysis = BlobAnalysis().findBlobs(image)
        rawGrid = GridPoints().findGridPoints(analysis)
        (grid, downVector, rightVector) = self.findDist(rawGrid)
        grid = self.eliminateOutsideGrid(grid, downVector, rightVector)
        return (grid, downVector, rightVector)
    def findDist(self, rawGrid):
        (closest, totalDiffMax, totalDiffMin, totalLabels, diffX, diffY) = rawGrid
        maxX, maxY = zip(*totalDiffMax)
        minX, minY = zip(*totalDiffMin)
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
            curMin = point if curMin == None or grid[point][0][0] - grid[point][0][1] < grid[curMin][0][0] - grid[curMin][0][1] else curMin
        return (grid[curMin][0][0]- 20,grid[curMin][0][1])
    def eliminateOutsideGrid(self,grid, downVector, rightVector):
        outputGrid = []
        print("Eliminating points outside of grid...")
        for i in range(0,len(grid)):
            # cv2.putText(image,str(self.connectedPoints(grid, i, downVector, rightVector, image)[0]), grid[i][0],cv2.FONT_HERSHEY_COMPLEX,2,(0,255,0),2)
            pointsConnected = self.connectedPoints(grid, i, downVector, rightVector)
            if (pointsConnected > 5): 
                outputGrid.append(grid[i])
            print(f"\rPoint {i} of {len(grid)} is connected to {pointsConnected} points", end="", flush=True)
        print()
        return outputGrid
    def connectedPoints(self, grid, i, downVector, rightVector):
        total = 0
        for j in range(4):
            prevPoint = None
            for k in range(0, len(grid)):
                for l in range(0, len(grid)):
                    comparePoint = self.isConnected(grid, i, j, grid[l], prevPoint, downVector, rightVector)
                    if comparePoint != None:
                        total += 1
                        prevPoint = comparePoint
        return (total)
    def isConnected(self, grid, i, j, comparePoint, findPoint, downVector, rightVector):
        point = grid[i]
        dir = (downVector, (-downVector[0], -downVector[1]), rightVector, (-rightVector[0], -rightVector[1]))
        if findPoint == None:
            findPoint = point
        if self.comparePoints((findPoint[0][0] + dir[j][0],findPoint[0][1] + dir[j][1]),comparePoint[0],40):
            return comparePoint
        return None
    def calcRemains(self, grid, a10,downVector, rightVector):
        newGrid = []
        for i in range(10):
            newGrid.append([])
            for j in range(10):
                newGrid[i].append(None)
        newGrid[9][0] = a10
        comparePoint = None
        for i in range(9,-1,-1):
            for j in range(10):
                if newGrid[i][j] != None: 
                    continue
                if j == 0:
                    comparePoint = (newGrid[i+1][0][0] - downVector[0], newGrid[i+1][0][1] - downVector[1])
                else:
                    comparePoint = (newGrid[i][j-1][0] + rightVector[0], newGrid[i][j-1][1] + rightVector[1])
                for point in grid:
                    if self.comparePoints((point[0][0], point[0][1]), comparePoint,90):
                        newGrid[i][j] = (point[0][0], point[0][1])
                        break
                if newGrid[i][j] == None:
                    newGrid[i][j] = comparePoint
        return newGrid
    def writeNames(self, grid, image):
        print("Writing coordinates...")
        for i in range(0, len(grid)):
            for j in range(0, len(grid[i])):
                cv2.putText(image, (chr(i + 97) + str(j + 1)).upper(), (int(grid[i][j][0]-15), int(grid[i][j][1])), cv2.FONT_HERSHEY_COMPLEX, 2,(0,255,255),2)
        return image
    def putDots(self, grid, image):
        for line in grid:
            for point in line:
                cv2.circle(image,(int(point[0]), int(point[1])),5,(0,0,255),5)
        return image
    def comparePoints(self, origin, comparePoint, allowance):
        return comparePoint[0] - allowance < origin[0] < comparePoint[0] + allowance and comparePoint[1] - allowance < origin[1] < comparePoint[1] + allowance
        

yellowimage = cv2.imread('battle gul1.jpg', cv2.IMREAD_COLOR)


class ColorThresholding:
    def yellowThreshold(self, image):
        image = cv2.cvtColor(image, cv2.COLOR_BGR2HSV)
        kernel = numpy.ones((5, 5), numpy.uint8)
        
        lower_yellow = (19, 130, 220)
        upper_yellow = (27, 220, 255)
        
        thresh = cv2.inRange(image, lower_yellow, upper_yellow)
        thresh = cv2.morphologyEx(thresh, cv2.MORPH_CLOSE, kernel)
        return thresh

class FindYellow:
    def yellowGrid(self, image):
        print("Finding yellow grid...")
        grid_centers = GridAnalysis().findGridCenters(image)
        if not grid_centers:
            print("Could not detect the 10 by 10 grid.")
            return []

        yellow_mask = ColorThresholding().yellowThreshold(image)
        component_count, _, stats, centroids = cv2.connectedComponentsWithStats(
            yellow_mask,
            8,
            cv2.CV_32S,
        )
        positions = []
        for component in range(1, component_count):
            if stats[component, cv2.CC_STAT_AREA] < 100:
                continue

            center_x, center_y = centroids[component]
            row, column = min(
                (
                    (row_index, column_index)
                    for row_index in range(10)
                    for column_index in range(10)
                ),
                key=lambda cell: (
                    (grid_centers[cell[0]][cell[1]][0] - center_x) ** 2
                    + (grid_centers[cell[0]][cell[1]][1] - center_y) ** 2
                ),
            )
            position = f"{chr(ord('A') + row)}{column + 1}"
            positions.append(position)
            cv2.putText(
                image,
                position,
                (int(center_x) + 35, int(center_y)),
                cv2.FONT_HERSHEY_SIMPLEX,
                1.2,
                (0, 0, 255),
                3,
            )

        print("Yellow pegs found at:", ", ".join(positions))
        showFitted("Yellow threshold", yellow_mask)
        return positions



#for i in range(0,len(input)):
    #GridAnalysis().startAnalysis(input[i], i)

FindYellow().yellowGrid(yellowimage)
showFitted('Yellow positions', yellowimage)


cv2.waitKey(0)
cv2.destroyAllWindows()
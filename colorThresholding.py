import cv2
import numpy as np

image = cv2.imread('battle gul.jpg', cv2.IMREAD_COLOR)
image = cv2.resize(image, (900, 960))
image = cv2.cvtColor(image, cv2.COLOR_BGR2HSV)
kernel = np.ones((5, 5), np.uint8)

lower_yellow = (19, 130, 220)
upper_yellow = (27, 220, 255)

thresh = cv2.inRange(image, lower_yellow, upper_yellow)
thresh = cv2.morphologyEx(thresh, cv2.MORPH_CLOSE, kernel)

cv2.imshow('Original Image', cv2.cvtColor(image, cv2.COLOR_HSV2BGR))
cv2.imshow('Thresholded Image', thresh)
cv2.waitKey(0)
cv2.destroyAllWindows()
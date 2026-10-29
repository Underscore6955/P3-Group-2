import cv2

image = cv2.imread('battle gul.jpg')

lower_yellow = (45, 165, 215)
upper_yellow = (125, 245, 255)

thresh = cv2.inRange(image, lower_yellow, upper_yellow)

cv2.imshow('Original Image', image)
cv2.imshow('Thresholded Image', thresh)
cv2.waitKey(0)
cv2.destroyAllWindows()
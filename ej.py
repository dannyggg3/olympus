import sys, json, time

# Load the data that PHP sent us
try:
    data = (sys.argv[1])

    print(data)
except:
    print ('ERROR')
    sys.exit(1)


# data= (data.replace("[",""))
# data= (data.replace("]",""))

# data=data.split(",");

# print(len("000"))


# for a in range(0,len(data)):
#     print(data[a])


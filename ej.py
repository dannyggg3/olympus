import sys, json, time

# Load the data that PHP sent us
try:
    data = (sys.argv[1])
except:
    print ('ERROR')
    sys.exit(1)


data= (data.replace("[",""))
data= (data.replace("]",""))

data=data.split(",");
print(data[2])


time.sleep(4);

print("hola")

time.sleep(10);

print("hola")
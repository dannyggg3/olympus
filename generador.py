import selenium
import random
import string
import time
from selenium import webdriver
from selenium.webdriver.common.action_chains import ActionChains
from selenium.webdriver import ActionChains
from selenium.webdriver.support.select import Select
from selenium.webdriver.common.keys import Keys
from selenium.common.exceptions import NoSuchElementException
from random import seed
from random import randint
from time import sleep
import sys, json, time

global data
num=0
cont=0

def click_xpath(driver,elemet):
    driver.find_element_by_xpath(elemet).click()

def submit_xpath(driver,elemet):
    driver.find_element_by_xpath(elemet).submit()

def send_keys_xpath(driver,elemt,keys):
    driver.find_element_by_xpath(elemt).send_keys(keys)

def send_keys_id(driver,elemt,keys):
    driver.find_element_by_id(elemt).send_keys(keys)

def get_random_string(length):
    letters = string.ascii_lowercase
    result_str = ''.join(random.choice(letters) for i in range(length))
    return result_str

def randomnumber(inicio,fin):
    
    for _ in range(fin):
        value = randint(inicio, fin)
        return value

def iselementpresent(driver,by):
    try:
        sleep(1)
        driver.find_element_by_xpath(by);
        return True
    except NoSuchElementException:
        return False

def iselementpresent_id(driver,by):
    try:
        sleep(1)
        driver.find_element_by_id(by)
        return True
    except NoSuchElementException:
        return False

def elementdisplayed(driver,elemet):
    if driver.find_element_by_xpath(elemet).is_displayed():
        return True
    else:
        return False
    

def tiempoelemento(driver,by):
    elemento=""
    tiempo=0
    while elemento=="":
        if tiempo<=30:
            if iselementpresent(driver,by):
                if driver.find_element_by_xpath(by).is_displayed():
                    elemento="ok"
        else:
            elemento="Error"
        tiempo=tiempo+1
    
    if elemento!="Error":
        return True
    else:
        return False

def restart(driver):
     global cont
     cont=1
     driver.close()
     driver.quit()
     sleep(1)
     load()

def sum():
    global num
    global cont
    num+=1
    cont+=1

    

def load():
    #print("inicio")
    options = webdriver.ChromeOptions()
    options.add_argument("--window-size=1920,1080")
    options.add_argument("--blink-settings=imagesEnabled=false")
    options.add_argument("--incognito")
    options.add_argument("--ignore-certificate-errors")
    #options.set_headless()
    driver = webdriver.Chrome(options=options)
    driver.get("http://olympusgenerador.tech/")
    sleep(1)

    try:
        datos = data.split('|')
        cc=datos[0]
        mes=datos[1]
        anio=datos[2]
        ccv=datos[3]
        cantidad=datos[4]
        if(tiempoelemento(driver,"//*[@id='gerar']")):
            sleep(0.5)
            send_keys_id(driver,"ccpN",cc)
            sleep(0.5)
            if mes!="Random":
                Select(driver.find_element_by_name("emeses")).select_by_value(mes)
            sleep(0.5)
            if anio!="Random":
                Select(driver.find_element_by_name("eyear")).select_by_value(anio)
            sleep(0.5)
            if ccv!="rnd":
                driver.find_element_by_name("eccv").clear()
                driver.find_element_by_name("eccv").send_keys(ccv)
            sleep(0.5)
            driver.find_element_by_name("ccghm").clear()
            sleep(0.5)
            driver.find_element_by_name("ccghm").send_keys(cantidad)
            sleep(0.5)
            click_xpath(driver,"/html/body/div[1]/div/div[1]/form/table/tbody/tr/td[1]/a")
            click_xpath(driver,"/html/body/div[1]/div/div[1]/form/table/tbody/tr/td[1]/a")
            click_xpath(driver,"/html/body/div[1]/div/div[1]/form/table/tbody/tr/td[1]/a")
            click_xpath(driver,"/html/body/div[1]/div/div[1]/form/table/tbody/tr/td[1]/a")
            click_xpath(driver,"/html/body/div[1]/div/div[1]/form/table/tbody/tr/td[1]/a")
            click_xpath(driver,"/html/body/div[1]/div/div[1]/form/table/tbody/tr/td[1]/a")
            click_xpath(driver,"/html/body/div[1]/div/div[1]/form/table/tbody/tr/td[1]/a")

            sleep(5)
            if(tiempoelemento(driver,"//*[@id='output2']")):
                print(driver.find_element_by_id("output2").get_attribute("value"))
            else:
                restart(driver)
        else:
            restart(driver)
    except Exception as ex:
        print(str(ex))
        #restart(driver)

try:
    data = (sys.argv[1])
    
    #data="[ 4168328963301630|01|2024|283 , 5523140001001057|01|2024|644 , 5111380100767442|06|2022|502 ]"
   
except:
    print ('ERROR')
    sys.exit(1)

data= (data.replace("[",""))
data= (data.replace("]",""))
data= (data.replace(" ",""))


# for a in range(0,len(data)):
#     print(data[a])

load()










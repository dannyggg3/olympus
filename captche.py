from anticaptcha.imagecaptcha import imagecaptcha
import urllib.request
import requests

solver = imagecaptcha()
solver.set_verbose(1)
solver.set_key("02c628e45f6f55e7cf03eedf069f8882")

def imagencaptche(imagen):
    # The following way works. Ref: https://stackoverflow.com/a/45358832/6064933
    req = urllib.request.Request(imagen, headers={'User-Agent': 'Mozilla/5.0'})
    with open("captche.jpg", "wb") as f:
        with urllib.request.urlopen(req) as r:
            f.write(r.read())

    captcha_text = solver.solve_and_return_solution("captche.jpg")
    if captcha_text != 0:
        return captcha_text
    else:
        return ""
#https://opfcaptcha-prod.s3.amazonaws.com/f34fee8c78be4d2f913b40c602fcfd98.jpg?AWSAccessKeyId=AKIA5WBBRBBBSCNX2IYZ&Expires=1610571122&Signature=iVZHY%2BGu%2B4Br8W5M7nzkc%2F%2FudN0%3D

def estadocc(cc):
    url = "http://52.15.34.184/ws-olympus/ajax/dead.php?op=estadocc&cc="+cc
    payload={}
    headers = {}
    response = requests.request("GET", url, headers=headers, data=payload)
    if(response.text=="1"):
        return True
    else:
        return False

def updatecc(cc,estado):
    url = "http://52.15.34.184/ws-olympus/ajax/dead.php?op=updatecc&cc="+cc+"&estado="+estado
    payload={}
    headers = {}
    requests.request("GET", url, headers=headers, data=payload)



# url = "http://52.15.34.184/ws-olympus/ajax/dead.php?op=estadocc&cc=4381085002233643|06|2024|746"
# payload={}
# headers = {}
# response = requests.request("GET", url, headers=headers, data=payload)
# if(response.text=="1"):
#     print("1")
# else:
#     print("0")






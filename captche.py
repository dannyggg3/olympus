from anticaptcha.imagecaptcha import imagecaptcha

solver = imagecaptcha()
solver.set_verbose(1)
solver.set_key("02c628e45f6f55e7cf03eedf069f8882")

def imagencaptche(imagen):
    captcha_text = solver.solve_and_return_solution(imagen)
    if captcha_text != 0:
        return captcha_text
    else:
        return ""
#https://opfcaptcha-prod.s3.amazonaws.com/f34fee8c78be4d2f913b40c602fcfd98.jpg?AWSAccessKeyId=AKIA5WBBRBBBSCNX2IYZ&Expires=1610571122&Signature=iVZHY%2BGu%2B4Br8W5M7nzkc%2F%2FudN0%3D



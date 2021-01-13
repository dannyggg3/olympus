
import anticaptcha.imagecaptcha
from anticaptcha.imagecaptcha import imagecaptcha

solver = imagecaptcha()
solver.set_verbose(1)
solver.set_key("460483067b2d8bdcebec102feb88d6db")

def imagencaptche(imagen):
    captcha_text = solver.solve_and_return_solution(imagen)
    if captcha_text != 0:
        return captcha_text
    else:
        return ""
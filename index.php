<?php

// This is the data you want to pass to Python
$data = array('5132770120750680|01|2023|607','5132770120752058|01|2023|944','5132770120758071|03|2022|328');









// Execute the python script with the JSON data
$result = shell_exec('python C:/xampp/htdocs/olympus/shopbob.py ' . escapeshellarg(json_encode($data)));

print_r($result);
// // Decode the result
// $resultData = json_decode($result, true);
// // This will contain: array('status' => 'Yes!')
// var_dump($resultData);
?>



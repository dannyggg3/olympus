<?php 

	header("Access-Control-Allow-Methods: PUT, GET, POST, DELETE, OPTIONS");
	header("Access-Control-Allow-Headers: Content-Type, Content-Length, Accept-Encoding");
	header("Access-Control-Allow-Origin: *");
    require_once "../modelos/Dead.php";
    
    $licence_id=isset($_POST["licence_id"])? limpiarCadena($_POST["licence_id"]):"";
    $cc=isset($_POST["cc"])? limpiarCadena($_POST["cc"]):"";
    $date=isset($_POST["date"])? limpiarCadena($_POST["date"]):"";
    $sql=isset($_POST["sql"])? limpiarCadena($_POST["sql"]):"";
    $gate_id=isset($_POST["gate_id"])? limpiarCadena($_POST["gate_id"]):"";

	$dead=new Dead();
	
	switch ($_GET["op"]){

        case 'noti':
            print_r($dead->enviarNoti());
        break;

        case 'login':

            $obj = json_decode(file_get_contents('php://input'));

            if(!empty($obj->token)){

                $estadoChk=$dead->estadoCheker()->fetch_object();

                if((int)$estadoChk->estado==1){

                    $rspta=$dead->login($obj->usuario,$obj->clave)->fetch_object();
                    if(!empty($rspta)){

                        if((int)$rspta->active==1){

                            if((int)$rspta->ban==1){

                                $resp=array("estado"=>"error",
                                            "mensaje"=>$rspta->mensajeban);
                                echo json_encode($resp);

                            }else{
                                if((int)$rspta->credits >= 10){


                                    //#####
                                    // $estadoUsuario=$dead->estadousuario($obj->usuario)->fetch_object();
                                    // if(empty($estadoUsuario)){
        
                                        $gates=$dead->gates();
        
                                        while($row=$gates->fetch_object()){
                                            $resp[]=$row;
                                        }
                    
                                        if(!empty($resp)){
                                            $gates=$resp;
                                        }else{
                                            $gates=[];
                                        }
                                        if(!empty($obj->token)){
                                            $resp=$dead->updateIdNotification($obj->token,$obj->usuario);

                                        }
                                        $resp=array("estado"=>"ok",
                                                    "usuario"=>$rspta,
                                                    "gates"=>$gates,
                                                    "mensaje"=>"Bienvenido");
                                        echo json_encode($resp);
                
                                    // }else{
                                    //     $resp=array("estado"=>"error",
                                    //                 "mensaje"=>"Tienes corriendo un proceso en otro dispositivo");
                                    //                 echo json_encode($resp);
                                    // }
        
                                    //###
                                }else{
                                    $resp=array("estado"=>"error",
                                            "mensaje"=>"Creditos insuficientes para ingresar al OLYMPUS");
                                echo json_encode($resp);
                                }

                            }
                        }else{

                            $resp=array("estado"=>"error",
                            "mensaje"=>"Usuario inactivo");
                echo json_encode($resp);

                        }

                        

                        
            
                    }else{
                        $resp=array("estado"=>"error",
                                    "mensaje"=>"Error de usuario o clave");
                        echo json_encode($resp);
                    } 
                }else{
                    $resp=array("estado"=>"error",
                    "mensaje"=>$estadoChk->mensaje);
                    echo json_encode($resp);
                }  
            }else{
                    $resp=array("estado"=>"error",
                    "mensaje"=>"VERSION NO COMPATIBLE");
    echo json_encode($resp);
            }
            
        break;

        case 'estadocc':
            if(!empty($_GET['cc'])){
                
                $resp=$dead->estadocc($_GET['cc']);
                if($resp==false){
                    echo '0';
                }else{
                    if(!empty($resp->fetch_object())){
                        echo '1';
                    }else{
                        echo '0';
                    }
                }
                
            }
        
        break;

        case 'cancelar':
            $obj = json_decode(file_get_contents('php://input'));
            if(!empty($obj->usuario)){

                $rspta=$dead->cancelar($obj->usuario);

                if($rspta){
                    $resp=array("estado"=>"ok",
                                "mensaje"=>"Cancelado el proceso");
                    echo json_encode($resp);
                }else{
                    $resp=array("estado"=>"error",
                                "mensaje"=>"Error de usuario o clave");
                    echo json_encode($resp);
                } 
            }

        break;

        case 'misccs':

            $obj = json_decode(file_get_contents('php://input'));
            if(!empty($obj->usuario)){

                $credits=$dead->creditos($obj->usuario)->fetch_object();

                $rsptalives=$dead->selectCcsLive20($obj->usuario);

                $lives="";
                    while($row=$rsptalives->fetch_object()){
                        $lives.=$row->cc." - ".$row->pais." - ".$row->gate."\n";
                    }

                $rsptaDeads=$dead->selectCcsDead20($obj->usuario);

                $deads="";
                    while($row=$rsptaDeads->fetch_object()){
                        $deads.=$row->cc."\n";
                    }

                if(!empty($rsptalives)){
                    $resp=array("estado"=>"ok",
                                "lives"=>$lives,
                                "deads"=>$deads,
                                "credits"=>$credits->credits
                            );
                    echo json_encode($resp);
                }else{
                    $resp=array("estado"=>"error",
                                "mensaje"=>"Error del sistema");
                    echo json_encode($resp);
                } 
            } 

        break;

        case 'selectCcs':
            $obj = json_decode(file_get_contents('php://input'));
            if(!empty($obj->usuario)){

                $rspta=$dead->selectCcs($obj->usuario,$obj->id);

                $credits=$dead->creditos($obj->usuario)->fetch_object();

                $test="";
                $numcc=0;
                    while($row=$rspta->fetch_object()){
                        $test.=$row->cc."\n";
                        $numcc++;
                    }
                

                $rsptalives=$dead->selectCcsLive($obj->usuario,$obj->id);

                $lives="";
                $numlive=0;
                    while($row=$rsptalives->fetch_object()){
                        $lives.=$row->cc." - ".$row->pais." - ".$row->gate."\n";
                        $numlive++;
                    }

                $rsptaDeads=$dead->selectCcsDead($obj->usuario,$obj->id);

                $deads="";
                $numdead=0;
                    while($row=$rsptaDeads->fetch_object()){
                        $deads.=$row->cc."\n";
                        $numdead++;
                    }

                if(!empty($rspta)){
                    $resp=array("estado"=>"ok",
                                "test"=>$test,
                                "lives"=>$lives,
                                "deads"=>$deads,
                                "credits"=>$credits->credits,
                                "numcc"=>$numcc,
                                "numdead"=>$numdead,
                                "numlive"=>$numlive
                            );
                    echo json_encode($resp);
                }else{
                    $resp=array("estado"=>"error",
                                "mensaje"=>"Error del sistema");
                    echo json_encode($resp);
                } 
            }

        break;

        case 'guardarccs':

            $obj = json_decode(file_get_contents('php://input'));

            if(!empty($obj->usuario)){
                $rspta=$dead->login($obj->usuario,$obj->clave)->fetch_object();
                if(!empty($rspta)){
                    if((int)$rspta->credits>=10){

                        $estadoUsuario=$dead->estadousuario($obj->usuario)->fetch_object();
                        if(empty($estadoUsuario)){
                            $resp=explode("\n",$obj->ccs);
                            $cont=0;
    
                            // while($cont<count($resp)){
                            //     $dead->insertapk($resp[$cont],$obj->usuario,$obj->id,$obj->gate);
                            //     $cont++;
                            // }
    
                            // if($obj->gate==3){
                            //     $result = shell_exec('python C:/xampp/htdocs/olympus/chicos.py ' . escapeshellarg(json_encode($resp)));
                            // }

                            // if($obj->gate==8){
                            //     $result = shell_exec('python C:/xampp/htdocs/olympus/shopbob.py ' . escapeshellarg(json_encode($resp)));
                            // }

                            // if($obj->gate==11){
                            //     $result = shell_exec('python C:/xampp/htdocs/olympus/Dionisio.py ' . escapeshellarg(json_encode($resp)));
                            // }

                            // if($obj->gate==13){
                            //     $result = shell_exec('python C:/xampp/htdocs/olympus/demeter.py ' . escapeshellarg(json_encode($resp)));
                            // }

                            $resp=array("estado"=>"error",
                            "mensaje"=>"Pida la aplicacion actualizada");
                            echo json_encode($resp);
    
                        }else{
                            $resp=array("estado"=>"error",
                                        "mensaje"=>"Tienes un identificador corriendo");
                                        echo json_encode($resp);
                        }

                    }else{
                        $resp=array("estado"=>"error",
                        "mensaje"=>"No posee creditos");
                        echo json_encode($resp);
                    }
                }else{
                    $resp=array("estado"=>"error",
                                "mensaje"=>"Error de usuario o clave");
                    echo json_encode($resp);
                } 
            }


        break;

        case 'guardarccsN':

            $obj = json_decode(file_get_contents('php://input'));

            if(!empty($obj->usuario)){
                $rspta=$dead->login($obj->usuario,$obj->clave)->fetch_object();
                if(!empty($rspta)){
                    if((int)$rspta->credits>=10){

                        $estadoUsuario=$dead->estadousuario($obj->usuario)->fetch_object();
                        if(empty($estadoUsuario)){
                            $resp=explode("\n",$obj->ccs);
                            $resp=array_unique($resp);
                            $cont=0;
    
                            while($cont<count($resp)){
                                if($resp[$cont]!=""){
                                    $dead->insertapk($resp[$cont],$obj->usuario,$obj->id,$obj->gate);
                                }
                                
                                $cont++;
                            }

                            //echo '{"usuario":"'.$obj->usuario.'","clave":"bart","ccs":"'.$obj->ccs.'","id":"140108342","gate":"'.$obj->gate.'"}';

                            //##
                            $curl = curl_init();

                                curl_setopt_array($curl, array(
                                CURLOPT_URL => 'http://'.$obj->ip.'/olympus/ws-olympus/ajax/dead.php?op=runGate',
                                CURLOPT_RETURNTRANSFER => true,
                                CURLOPT_ENCODING => '',
                                CURLOPT_MAXREDIRS => 10,
                                CURLOPT_TIMEOUT => 0,
                                CURLOPT_FOLLOWLOCATION => true,
                                CURLOPT_HTTP_VERSION => CURL_HTTP_VERSION_1_1,
                                CURLOPT_CUSTOMREQUEST => 'POST',
                                CURLOPT_POSTFIELDS =>json_encode($obj),
                                CURLOPT_HTTPHEADER => array(
                                    'Content-Type: application/json'
                                ),
                                ));

                                $response = curl_exec($curl);

                                if(curl_errno($curl)){
                                    echo 'Curl error: ' . curl_error($curl);
                                }

                                curl_close($curl);
                                echo $response;

                            //##
    
                            // $resp=array("estado"=>"ok",
                            // "mensaje"=>"Datos guardados");
                            // echo json_encode($resp);
                            
    
                        }else{
                            $resp=array("estado"=>"error",
                                        "mensaje"=>"Tienes un identificador corriendo");
                                        echo json_encode($resp);
                        }

                    }else{
                        $resp=array("estado"=>"error",
                        "mensaje"=>"No posee creditos");
                        echo json_encode($resp);
                    }
                }else{
                    $resp=array("estado"=>"error",
                                "mensaje"=>"Error de usuario o clave");
                    echo json_encode($resp);
                } 
            }


        break;

        case 'runGate':

            $obj = json_decode(file_get_contents('php://input'));

            if(!empty($obj->usuario)){
                $resp=explode("\n",$obj->ccs);
    
                if($obj->gate==3){
                    $result = shell_exec('python C:/xampp/htdocs/olympus/chicos.py ' . escapeshellarg(json_encode($resp)));
                }
    
                if($obj->gate==8){
                    $result = shell_exec('python C:/xampp/htdocs/olympus/shopbob.py ' . escapeshellarg(json_encode($resp)));
                }

                if($obj->gate==9){
                    $result = shell_exec('python C:/xampp/htdocs/olympus/apollo.py ' . escapeshellarg(json_encode($resp)));
                }
    
                if($obj->gate==11){
                    $result = shell_exec('python C:/xampp/htdocs/olympus/Dionisio.py ' . escapeshellarg(json_encode($resp)));
                }
    
                if($obj->gate==13){
                    $result = shell_exec('python C:/xampp/htdocs/olympus/demeter.py ' . escapeshellarg(json_encode($resp)));
                }
                if($obj->gate==18){
                    $result = shell_exec('python C:/xampp/htdocs/olympus/semana.py ' . escapeshellarg(json_encode($resp)));
                }
            }
            

        break;

        case 'updatecc':
            if(!empty($_GET['cc'])){
                
                $resp=$dead->updateCcApk($_GET['cc'],$_GET['estado']);
                if($resp){
                    echo '1';
                }else{
                    echo '0';
                }
            }
        break;

		case 'saveDead':
                $rspta=$dead->insertDead($licence_id,$cc,$date);

                if($rspta){
                    echo '1';
                }else{
                    echo '0';
                }
        break;
        
        case 'selectDead':
            $rspta=$dead->selectDead();
            while($reg=$rspta->fetch_object()){
               $resp[]=$reg;
            }
            if(empty($resp)){
                $rspta=array("status"=>"error",
                             "mensaje"=>'sin datos');
                    echo json_encode($rspta);
            }else{
                $reeturn=array("status"=>'Ok',
                                "cc"=>$resp);
                echo json_encode($reeturn);
            }
        break;
        
    case 'proxy':
		$resp=$dead->proxy()->fetch_object();
		if(!empty($resp)){
			echo $resp->list_protocol."://".$resp->list_ip.":".$resp->list_port;

		}else{
			echo "0";
		}
		
	break;
	
	case 'proxyUp':
	    
		$resp=$dead->proxyUp($_GET['ip']);
		
	break;

        case 'selectDeadId':
            $rspta=$dead->selectDeadLicence( $licence_id);
            $deads='';
            
            while($row=$rspta->fetch_object()){
            $deads.=$row->cc. ' ' .$row->date. '*';
            }
            echo $deads;
        break;
        
          case 'selectGateBin':

            $rspta=$dead->gatesBins( $cc);
            $gates='';
            while($row=$rspta->fetch_object()){

            $gates.=$row->name. '*';

            }
            
            echo $gates;
        break;


        case 'selectSQL':
            $rspta=$dead->selectSQL($sql);
            while($reg=$rspta->fetch_object()){
                $resp[]=$reg;
             }
            if(empty($resp)){
                $rspta=array("status"=>"error",
                                "mensaje"=>'No hay datos');
                    echo json_encode($rspta);
            }else{
                $reeturn=array("status"=>'Ok',
                                "datos"=>$resp);
                echo json_encode($reeturn);
            }
        break;

        case 'insertLive':
            $rspta=$dead->insertLive($licence_id,$gate_id,$cc,$date);

            if($rspta){
                echo '1';
            }else{
                echo '0';
            }
        break;
        
		default:
		echo 'ENVIAR LA VARIABLE OP POR METODO GET';
		break;
		

	}
?>
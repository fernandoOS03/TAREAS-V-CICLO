package com.tarea.spring_security.controller;

import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
public class UserController {

	@GetMapping("/inicio")
    public String inicio (){
		return "hola querido usuario";
	}
	
	@GetMapping("/user")
	public String user () {
		return "información confidencial";
	}
	
	@GetMapping("/admin")
	public String admin() {
		return "Bienvenido a la zona de administración";
	}

}

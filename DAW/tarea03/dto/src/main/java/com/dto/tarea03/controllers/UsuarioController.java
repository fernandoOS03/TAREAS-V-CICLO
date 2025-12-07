package com.dto.tarea03.controllers;

import org.springframework.http.HttpStatus;
import org.springframework.http.HttpStatusCode;
import org.springframework.http.ResponseEntity;
import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestMapping;

import com.dto.tarea03.dto.UsuarioRequest;
import com.dto.tarea03.dto.UsuarioResponse;
import com.dto.tarea03.service.UsuarioService;

import jakarta.validation.Valid;
import lombok.RequiredArgsConstructor;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;


@Controller
@RequiredArgsConstructor
@RequestMapping("/api/usuarios")
public class UsuarioController {
	private final UsuarioService usuarioService;
	
	@GetMapping("/{id}")
	public ResponseEntity<UsuarioResponse> obtenerUsuario(@PathVariable Integer id){
		return ResponseEntity.ok(usuarioService.obtenerPorID(id));
	}
	
	@PostMapping
	public ResponseEntity<UsuarioResponse> CrearUsuario(@Valid @RequestBody UsuarioRequest request) {
		
		UsuarioResponse nuevoUsuario = usuarioService.crearUsuario(request);
		
		return ResponseEntity.status(HttpStatus.CREATED).body(nuevoUsuario);
	}
	
	

}
	
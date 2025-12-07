package com.dto.tarea03.dto;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Size;

public record UsuarioRequest(
		@NotBlank(message = "El nombre es obligatorio")
		String name, 

		@NotBlank(message = "El apellido es obligatorio")
		String lastName, 
		
		Integer age, 
		
		@Size( min = 8 ,message = "La contraseña debe tener almenos 8 caracteres ")
		String password ) 
{}

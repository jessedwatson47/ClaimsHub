import {useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {z} from "zod";

const claimSchema = z.object({
  firstName: z.string(),
  lastName: z.string(),
  email: z.string().email("Invalid email address"),
  occurredAt: z.coerce.date(),
});

function CreateClaim() {
  const {
    register,
    handleSubmit,
    formState: {errors},
  } = useForm({
    resolver: zodResolver(claimSchema),
  });

  const onSubmit = (data) => {
    fetch("http://localhost:5212/claim", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
    });
    console.log("Form submitted: ", data);
  };

  return (
    <div className="flex flex-col items-center gap-4 p-8">
      <h1 className="text-2xl text-primary font-semibold">Enter incident details</h1>
      <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-2 bg-accent w-fit p-4 border-1 border-accent2/50 shadow-lg [&_label]:font-medium [&_label]:text-lg  [&_input]:">
        <label>First Name</label>
        <input {...register("firstName")} />
        {errors.firstName && <p className="text-red-500">{errors.firstName.message}</p>}

        <label>Last Name</label>
        <input {...register("lastName")} />
        {errors.lastName && <p className="text-red-500">{errors.lastName.message}</p>}

        <label>Email</label>
        <input {...register("email")} />
        {errors.email && <p className="text-red-500">{errors.email.message}</p>}

        <label>Date & Time</label>
        <input {...register("occurredAt")} type="datetime-local" />
        {errors.occurredAt && <p className="text-red-500">{errors.occurredAt.message}</p>}

        <button type="submit" className="button w-full! mt-4">
          Submit
        </button>
      </form>
    </div>
  );
}

export default CreateClaim;

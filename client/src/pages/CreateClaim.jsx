import {useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {z} from "zod";

const claimSchema = z.object({
  firstName: z.string(),
  lastName: z.string(),
  email: z.string().email("Invalid email address"),
  datetime: z.coerce.date(),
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
    console.log("Form submitted: ", data);
  };

  return (
    <div>
      <h1 className="text-2xl">Enter incident details</h1>
      <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-2 bg-zinc-800 w-fit">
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
        <input {...register("datetime")} type="datetime-local" />
        {errors.datetime && <p className="text-red-500">{errors.datetime.message}</p>}

        <button type="submit">Submit</button>
      </form>
    </div>
  );
}

export default CreateClaim;
